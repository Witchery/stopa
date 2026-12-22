"""STOPA: natrénuje malý klasifikátor odpovedí pre M11 a exportuje ho do JSON pre Unity.

Použitie:
  pip install scikit-learn
  python train_reply_model.py --train train.jsonl --test test.jsonl --out reply-m11.json

Riadok JSONL: {"lang":"sk","message":"naco to chces vediet","label":"keep"}
Návestia: share (prezradil údaj), keep (odmietol), verify (overuje, kto píše), none (nič z toho).
Do dát patria iba vymyslené údaje. Testovacie vety nesmú byť v tréningu.
"""
import argparse, collections, json, math, re, unicodedata


def normalize(text):
    text = unicodedata.normalize("NFD", text.lower())
    text = "".join(c for c in text if unicodedata.category(c) != "Mn")
    return re.sub(r"\s+", " ", text).strip()


def ngrams(text, low=2, high=4):
    """Znakové n-gramy po slovách, slovo je obalené medzerami. Toto treba presne zopakovať v C#."""
    out = []
    for word in normalize(text).split():
        word = " " + word + " "
        for n in range(low, high + 1):
            if len(word) <= n:
                out.append(word)
                break
            out += [word[i:i + n] for i in range(len(word) - n + 1)]
    return out


def predict(model, text):
    """Referenčný výpočet pre C#: vráti slovník návestie -> pravdepodobnosť."""
    counts = collections.Counter(g for g in ngrams(text) if g in model["grams"])
    values = {g: (1 + math.log(c)) * model["grams"][g][0] for g, c in counts.items()}
    norm = math.sqrt(sum(v * v for v in values.values())) or 1.0
    scores = list(model["bias"])
    for g, v in values.items():
        for k, w in enumerate(model["grams"][g][1:]):
            scores[k] += v / norm * w
    top = max(scores)
    exps = [math.exp(s - top) for s in scores]
    return {label: e / sum(exps) for label, e in zip(model["labels"], exps)}


def load(path):
    with open(path, encoding="utf-8") as f:
        return [json.loads(line) for line in f if line.strip()]


def train(rows):
    from sklearn.feature_extraction.text import TfidfVectorizer
    from sklearn.linear_model import LogisticRegression
    vec = TfidfVectorizer(analyzer=ngrams, sublinear_tf=True)
    x = vec.fit_transform([r["message"] for r in rows])
    clf = LogisticRegression(C=10, class_weight="balanced", max_iter=2000).fit(x, [r["label"] for r in rows])
    grams = {g: [round(float(vec.idf_[i]), 4)] + [round(float(w), 4) for w in clf.coef_[:, i]]
             for g, i in vec.vocabulary_.items()}
    return {"labels": list(clf.classes_), "bias": [round(float(b), 4) for b in clf.intercept_], "grams": grams}


def main():
    p = argparse.ArgumentParser()
    p.add_argument("--train", required=True)
    p.add_argument("--test", required=True)
    p.add_argument("--out", required=True)
    a = p.parse_args()
    rows, tests = load(a.train), load(a.test)
    seen = {(r["lang"], normalize(r["message"])) for r in rows}
    clash = [t["message"] for t in tests if (t["lang"], normalize(t["message"])) in seen]
    if clash:
        raise SystemExit(f"Testovacie vety sú aj v tréningu: {clash[:5]}")
    out = {"schema": "stopa-textmodel-v1", "models": {}, "vectors": []}
    for lang in sorted({r["lang"] for r in rows}):
        model = train([r for r in rows if r["lang"] == lang])
        out["models"][lang] = model
        res = []
        for t in (t for t in tests if t["lang"] == lang):
            probs = predict(model, t["message"])
            label = max(probs, key=probs.get)
            res.append((t["label"], label, probs[label], t["message"]))
            if len(out["vectors"]) < 40:
                out["vectors"].append({"lang": lang, "message": t["message"], "label": label, "p": round(probs[label], 3)})
        if not res:
            continue
        need = lambda lab: 0.6 if lab == "share" else 0.5
        sure = [r for r in res if r[2] >= need(r[1])]
        good = sum(r[0] == r[1] for r in res)
        sgood = sum(r[0] == r[1] for r in sure)
        false_share = [r for r in sure if r[1] == "share" and r[0] != "share"]
        print(f"[{lang}] tréning {sum(r['lang'] == lang for r in rows)}, test {len(res)}")
        print(f"  správne spolu {good}/{len(res)} = {good / len(res):.0%}")
        print(f"  isté odpovede {len(sure)}/{len(res)}, z nich správne {sgood} = {sgood / max(1, len(sure)):.0%} (treba aspoň 90 %)")
        print(f"  neprávom zapísaný únik: {len(false_share)} (najdôležitejšie číslo)")
        for r in res:
            if r[0] != r[1]:
                print(f"    čakané {r[0]:7} model {r[1]:7} {r[2]:.2f}  {r[3]}")
    with open(a.out, "w", encoding="utf-8") as f:
        json.dump(out, f, ensure_ascii=False, separators=(",", ":"))


if __name__ == "__main__":
    main()
