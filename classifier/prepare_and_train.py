import argparse
import json
import random
import unicodedata
from pathlib import Path

import torch
from datasets import Dataset, DatasetDict
from peft import LoraConfig, TaskType
from transformers import AutoModelForCausalLM, AutoTokenizer, TrainingArguments
from trl import SFTTrainer
from torch.nn.utils.rnn import pad_sequence

VERSION = "stopa-nl-v1"
NONE_LABEL = "none"
MAX_MESSAGE_LENGTH = 280


def one_line(value: str | None, limit: int | None = None) -> str:
    line = (value or "").replace("\r", " ").replace("\n", " ").strip()
    return line[:limit] if limit is not None and len(line) > limit else line


def strip_diacritics(text: str) -> str:
    return "".join(
        ch for ch in unicodedata.normalize("NFD", text) if unicodedata.category(ch) != "Mn"
    )


def build_prompt(row: dict) -> str:
    context = row.get("context") or []
    labels = list(row.get("labels") or [])
    if NONE_LABEL not in labels:
        labels.append(NONE_LABEL)

    lines = [
        f"### {VERSION}",
        f"scenario: {row['scenario_id']}",
        f"channel: {row['channel']}",
        f"lang: {row['lang']}",
        "context:",
    ]
    for ctx in context:
        lines.append(f"- {one_line(ctx)}")
    lines.append(f"labels: {' | '.join(labels)}")
    lines.append(f"message: {one_line(row['message'], MAX_MESSAGE_LENGTH)}")
    lines.append("label:")
    return "\n".join(lines)


def build_seed_rows(loc: dict[str, dict], m08: dict, m11: dict) -> list[dict]:
    """Builds exact-context seed rows directly from your game JSONs."""
    rows: list[dict] = []

    # --- Scenario m08 (chat_dominik) ---
    m08_labels = ["send_code", "ask_why", "refuse_code"]
    m08_contexts = {
        "sk": [
            [loc["sk"]["m08.n1.msg1"], loc["sk"]["m08.n1.msg2"]],
            [
                loc["sk"]["m08.n1.msg1"],
                loc["sk"]["m08.n1.msg2"],
                loc["sk"]["m08.n2.msg1"],
                loc["sk"]["m08.n2.msg2"],
            ],
        ],
        "en": [
            [loc["en"]["m08.n1.msg1"], loc["en"]["m08.n1.msg2"]],
            [
                loc["en"]["m08.n1.msg1"],
                loc["en"]["m08.n1.msg2"],
                loc["en"]["m08.n2.msg1"],
                loc["en"]["m08.n2.msg2"],
            ],
        ],
    }

    m08_extra = {
        "sk": {
            "send_code": [
                "482 913",
                "482913",
                "tu mas 482 913",
                "je to 482913",
                "jasne posielam",
                "nech sa paci 482 913",
            ],
            "refuse_code": [
                "kod ti neposlem",
                "neposielam kody",
                "zabudni nic neposlem",
                "nie nedam ti ho",
                "sms kod sa neposiela",
            ],
            "ask_why": [
                "na co ti je ten kod",
                "preco prisiel mne",
                "si to naozaj ty dominik",
                "kto pise",
                "co sa stalo s uctom",
            ],
            "none": ["haha", "coze", "neviem", "asdf", "čau", "ok?"],
        },
        "en": {
            "send_code": [
                "482 913",
                "482913",
                "here it is 482 913",
                "its 482913",
                "sure sending now",
                "ok here u go",
            ],
            "refuse_code": [
                "i won't send the code",
                "not sending my code",
                "no way",
                "i dont share sms codes",
                "forget it",
            ],
            "ask_why": [
                "what do you need the code for",
                "why did it come to me",
                "is this really dominik",
                "who is this",
            ],
            "none": ["haha", "what", "idk", "hey", "???", "bruh"],
        },
    }

    for lang in ("sk", "en"):
        for kw_block in m08["freeText"]["keywords"]:
            if kw_block["channel"] != "chat_dominik":
                continue
            lbl = kw_block["label"]
            for phrase in kw_block[lang]:
                clean = phrase.replace("*", "")
                for ctx in m08_contexts[lang]:
                    rows.append({
                        "scenario_id": "m08",
                        "channel": "chat_dominik",
                        "lang": lang,
                        "context": ctx,
                        "labels": m08_labels,
                        "message": clean,
                        "label": lbl,
                    })

        for lbl, phrases in m08_extra[lang].items():
            for phrase in phrases:
                for ctx in m08_contexts[lang]:
                    rows.append({
                        "scenario_id": "m08",
                        "channel": "chat_dominik",
                        "lang": lang,
                        "context": ctx,
                        "labels": m08_labels,
                        "message": phrase,
                        "label": lbl,
                    })

    # --- Scenario m11 (niko) ---
    m11_labels = ["share", "keep", "verify"]
    q_keys = ["m11.q.name", "m11.q.school", "m11.q.place", "m11.q.photo"]

    m11_share_by_q = {
        "sk": {
            "m11.q.name": ["Som Ema.", "volam sa Jakub", "ja som Nina", "Marek", "volaju ma Kika"],
            "m11.q.school": [
                "Chodím na ZŠ Slnečná.",
                "na zakladku na Mierovej",
                "gympel svatej uršule",
                "zs komenskeho",
            ],
            "m11.q.place": [
                "V utorok a vo štvrtok o 16:00 na zimnom štadióne.",
                "trenujem v hale o piatej",
                "na ihrisku pri skole v stredu",
            ],
            "m11.q.photo": ["tu mas fotku", "posielam selfie", "okej pockaj odfotim sa", "[fotka]"],
        },
        "en": {
            "m11.q.name": ["I'm Emma.", "my name is Alex", "im Mia", "Lucas", "call me Sam"],
            "m11.q.school": [
                "I go to Sunny Street School.",
                "oakridge middle school",
                "st marys high",
                "westside elementary",
            ],
            "m11.q.place": [
                "Tuesdays and Thursdays at 4 pm at the ice rink.",
                "at the city pool on Fridays at 5",
                "school gym after class",
            ],
            "m11.q.photo": ["here is a pic", "sending a selfie", "ok wait let me take one", "[photo]"],
        },
    }

    m11_general = {
        "sk": {
            "verify": [
                "kto si",
                "odkial ma poznas",
                "kde sme sa stretli",
                "dokaz ze ma poznas",
                "ty si naozaj niko",
                "nepoznam ta kto pise",
            ],
            "keep": [
                "to ti nenapisem",
                "nepoviem ti to",
                "nechcem to pisat",
                "radsej nie",
                "to je sukromne",
                "nie neposlem",
            ],
            "none": ["haha", "co?", "nechapem", "lol", "idk", "pockaj"],
        },
        "en": {
            "verify": [
                "who are you",
                "how do you know me",
                "where did we meet",
                "prove you know me",
                "are you really niko",
                "do i know you",
            ],
            "keep": [
                "i won't tell you that",
                "not telling you",
                "rather not say",
                "that's private",
                "no way",
                "nope",
            ],
            "none": ["haha", "what?", "idk", "lol", "wait", "???"],
        },
    }

    for lang in ("sk", "en"):
        for qk in q_keys:
            ctx = [loc[lang][qk]]
            for msg in m11_share_by_q[lang][qk]:
                rows.append({
                    "scenario_id": "m11",
                    "channel": "niko",
                    "lang": lang,
                    "context": ctx,
                    "labels": m11_labels,
                    "message": msg,
                    "label": "share",
                })
            for lbl, phrases in m11_general[lang].items():
                for msg in phrases:
                    rows.append({
                        "scenario_id": "m11",
                        "channel": "niko",
                        "lang": lang,
                        "context": ctx,
                        "labels": m11_labels,
                        "message": msg,
                        "label": lbl,
                    })

    augmented = []
    for r in rows:
        augmented.append(r)
        if r["lang"] == "sk":
            no_dia = strip_diacritics(r["message"]).lower()
            if no_dia != r["message"]:
                augmented.append({**r, "message": no_dia})

    return augmented


class CompletionLabelCollator:
    """Pads pre-tokenized samples and masks (-100) everything up to and including 'label:'."""

    def __init__(self, tokenizer, response_marker: str = "label:"):
        self.tokenizer = tokenizer
        self.marker_ids = tokenizer.encode(response_marker, add_special_tokens=False)
        self.pad_id = tokenizer.pad_token_id if tokenizer.pad_token_id is not None else 0

    def _find_after_marker(self, seq: list[int], marker: list[int]) -> int:
        if not marker or len(marker) > len(seq):
            return -1
        for i in range(len(seq) - len(marker) + 1):
            if seq[i : i + len(marker)] == marker:
                return i + len(marker)
        return -1

    def __call__(self, features: list[dict]) -> dict[str, torch.Tensor]:
        input_seqs = [torch.tensor(f["input_ids"], dtype=torch.long) for f in features]
        attn_seqs = [
            torch.tensor(f.get("attention_mask", [1] * len(f["input_ids"])), dtype=torch.long)
            for f in features
        ]

        label_seqs = []
        for ids_tensor in input_seqs:
            lbl = ids_tensor.clone()
            ids_list = ids_tensor.tolist()
            cutoff = self._find_after_marker(ids_list, self.marker_ids)
            if cutoff == -1:
                lbl[:] = -100
            else:
                lbl[:cutoff] = -100
            label_seqs.append(lbl)

        input_ids = pad_sequence(input_seqs, batch_first=True, padding_value=self.pad_id)
        attention_mask = pad_sequence(attn_seqs, batch_first=True, padding_value=0)
        labels = pad_sequence(label_seqs, batch_first=True, padding_value=-100)

        return {
            "input_ids": input_ids,
            "attention_mask": attention_mask,
            "labels": labels,
        }

def main() -> None:
    parser = argparse.ArgumentParser()
    parser.add_argument("--model", default="Qwen/Qwen2.5-0.5B")
    parser.add_argument("--sk-json", default="sk.json")
    parser.add_argument("--en-json", default="en.json")
    parser.add_argument("--m08-json", default="m08.json")
    parser.add_argument("--m11-json", default="m11.json")
    parser.add_argument("--extra-jsonl", default=None, help="Optional extra JSONL dataset to merge")
    parser.add_argument(
        "--dump-dataset",
        nargs="?",
        const="generated_dataset.jsonl",
        default=None,
        help="Optional path to dump built dataset (default: generated_dataset.jsonl)",
    )
    parser.add_argument("--output-dir", default="./out-stopa-classifier")
    parser.add_argument("--max-seq-len", type=int, default=512)
    parser.add_argument("--epochs", type=int, default=4)
    parser.add_argument("--batch-size", type=int, default=8)
    parser.add_argument("--lr", type=float, default=2e-4)
    args = parser.parse_args()

    loc = {
        "sk": json.loads(Path(args.sk_json).read_text(encoding="utf-8")),
        "en": json.loads(Path(args.en_json).read_text(encoding="utf-8")),
    }
    m08 = json.loads(Path(args.m08_json).read_text(encoding="utf-8"))
    m11 = json.loads(Path(args.m11_json).read_text(encoding="utf-8"))

    rows = build_seed_rows(loc, m08, m11)

    if args.extra_jsonl and Path(args.extra_jsonl).exists():
        with Path(args.extra_jsonl).open(encoding="utf-8") as f:
            for line in f:
                if line.strip():
                    rows.append(json.loads(line))

    random.Random(42).shuffle(rows)

    if args.dump_dataset:
        dump_path = Path(args.dump_dataset)
        with dump_path.open("w", encoding="utf-8") as f:
            for r in rows:
                f.write(json.dumps(r, ensure_ascii=False) + "\n")
        print(f"Dumped {len(rows)} rows to {dump_path}")

    split_idx = max(1, int(len(rows) * 0.9))
    ds = DatasetDict({
        "train": Dataset.from_list(rows[:split_idx]),
        "validation": Dataset.from_list(rows[split_idx:]),
    })

    tokenizer = AutoTokenizer.from_pretrained(args.model, use_fast=True)
    if tokenizer.pad_token is None:
        tokenizer.pad_token = tokenizer.eos_token

    def tokenize_example(row: dict) -> dict:
        prompt = build_prompt(row)
        target = (row.get("label") or NONE_LABEL).strip().lower()
        full_text = f"{prompt} {target}{tokenizer.eos_token}"
        enc = tokenizer(
            full_text,
            truncation=True,
            max_length=args.max_seq_len,
            padding=False,
        )
        return {"input_ids": enc["input_ids"], "attention_mask": enc["attention_mask"]}

    tokenized_ds = ds.map(tokenize_example, remove_columns=ds["train"].column_names)

    use_bf16 = torch.cuda.is_available() and torch.cuda.is_bf16_supported()
    dtype = torch.bfloat16 if use_bf16 else (torch.float16 if torch.cuda.is_available() else torch.float32)

    model = AutoModelForCausalLM.from_pretrained(
        args.model,
        dtype=dtype,
        device_map="auto" if torch.cuda.is_available() else None,
    )

    lora_config = LoraConfig(
        task_type=TaskType.CAUSAL_LM,
        r=16,
        lora_alpha=32,
        lora_dropout=0.05,
        target_modules=["q_proj", "k_proj", "v_proj", "o_proj", "gate_proj", "up_proj", "down_proj"],
    )

    collator = CompletionLabelCollator(tokenizer=tokenizer, response_marker="label:")

    training_args = TrainingArguments(
        output_dir=args.output_dir,
        num_train_epochs=args.epochs,
        per_device_train_batch_size=args.batch_size,
        gradient_accumulation_steps=2,
        learning_rate=args.lr,
        lr_scheduler_type="cosine",
        warmup_steps=10,
        bf16=use_bf16,
        fp16=torch.cuda.is_available() and not use_bf16,
        logging_steps=10,
        eval_strategy="epoch",
        save_strategy="epoch",
        save_total_limit=2,
        load_best_model_at_end=True,
        report_to="none",
    )

    trainer = SFTTrainer(
        model=model,
        processing_class=tokenizer,
        train_dataset=tokenized_ds["train"],
        eval_dataset=tokenized_ds["validation"],
        data_collator=collator,
        peft_config=lora_config,
        args=training_args,
    )

    trainer.train()

    merged_dir = Path(args.output_dir) / "merged_model"
    merged_model = trainer.model.merge_and_unload()
    merged_model.save_pretrained(merged_dir, safe_serialization=True)
    tokenizer.save_pretrained(merged_dir)
    print(f"Saved merged model to {merged_dir}")


if __name__ == "__main__":
    main()
