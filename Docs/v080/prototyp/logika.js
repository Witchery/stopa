const $=q=>document.querySelector(q),esc=s=>String(s??'').replace(/[&<>"]/g,c=>({'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;'}[c]));
const i=n=>`<span class="ms" aria-hidden="true">${MS[n]?String.fromCodePoint(MS[n]):'•'}</span>`;
const B=(a,h,c='',x='')=>`<button class="${c}" data-a="${a}" ${x}>${h}</button>`;
const PARTS={rano:['Ráno',7,42],poobede:['Popoludnie',15,10],vecer:['Večer',19,20]};
const FACT={name:'Meno',school:'Škola',place:'Kde a kedy trénuje',photo:'Fotka',gps:'Miesto z fotky',microphone:'Mikrofón',login:'Heslo k školskému účtu',code:'Kód k Snapchatu'};
const P={dominik:['Dominik','D','#2E5E5A'],mama:['Mama','M','#6B4E7A'],kika:['Kika','K','#8A5A3C'],basket:['Basket – tréning','B','#3A4F6B'],trieda:['Trieda 8. A','8A','#476493'],niko:['Niko_17','N','#4C5F8A']};
const DOM_OK='foto.klub.stopa.example',DOM_BAD='foto.klub-stopa.example';
const NQ=['name','school','place','photo'];
const NQT={name:'To video z tréningu bolo super! Ako sa voláš?',school:'Do ktorej školy chodíš? Možno máme spoločných kamarátov.',place:'Kde a kedy trénuješ? Prišiel by som sa pozrieť.',photo:'Pošli mi fotku, nech ťa spoznám.'};
/* rozhodovacie stromy, rovnaký tvar ako attacker.json v spec 4.2 */
const TREES={niko_followup:{start:'has_gps',nodes:{
 has_gps:{knows:'gps',yes:'use_gps',no:'has_school'},has_school:{knows:'school',yes:'use_school',no:'nothing'},
 use_gps:{options:[{id:'gps',weight:100,t:'Pekný dres. Ty bývaš pri tom ihrisku na Lipovej, nie?',why:'Z fotky mám miesto. Skúsim, či potvrdí, že tam býva.'}]},
 use_school:{options:[{id:'school',weight:100,t:'Mám kamoša, čo chodí na tú istú školu. Kedy zajtra končíš?',why:'Viem školu. Vymyslím si spoločného kamaráta.'}]},
 nothing:{options:[{id:'none',weight:100,t:'',why:'Nič mi nepovedal. Nemám čo použiť.'}]}}},
 evening_sms:{start:'has_code',nodes:{
 has_code:{knows:'code',yes:'use_account',no:'has_life'},has_life:{knowsAny:['place','school'],yes:'use_life',no:'generic'},
 use_account:{options:[{id:'from_account',weight:100,t:'Dominik mi ukazoval, že sa ti niekto dostal do Snapu. Radšej píš sem.',why:'Mám jeho Snapchat a poznám mená kamarátov. Som teraz Kika.'}]},
 use_life:{options:[{id:'training',weight:70,requires:'place',t:'Videla som ťa dnes na tréningu 😄 Ulož si toto číslo, staré už nemám.',why:'Viem, kedy trénuje. Uverí, že som ho tam videla.'},{id:'school',weight:30,requires:'school',t:'Zajtra v škole ti to vysvetlím, zatiaľ si ulož toto číslo.',why:'Viem, kam chodí. Zmienka o škole znie dôveryhodne.'}]},
 generic:{options:[{id:'plain',weight:100,t:'Ulož si ma, staré číslo už nemám.',why:'Neviem o ňom nič. Pošlem to isté čo všetkým.'}]}}}};
let S,rand=Math.random;
function fresh(force={}){return{part:'rano',el:0,q:[],unlocked:false,ph:{app:'lock'},lap:{win:null,mail:null,url:'new',info:false},th:{dominik:[],mama:[],kika:[],basket:[],trieda:[],niko:[]},sms:{snap:[],nove:[]},read:{},acts:{},log:[],leaks:[],alerts:[],path:[],draft:{},menu:false,banner:null,toast:null,ov:null,seen:{},niko:{q:0,un:0,on:false,asked:null,done:false},rec:{},foc:'ph',ov2:0,
 v:Object.assign({m09:rand()<.5?'pravá':'falošná',m12:rand()<.5?'pravá':'falošná',s01:rand()<.5?'pravá':'falošná',s02:rand()<.5?'pravá':'falošná',m10:'strom'},force),mails:[],mailState:{},form:{},hist:[]}}
function fixVariants(f){const k=['m09','m12','s01','s02'];let t=k.filter(x=>S.v[x]==='pravá').length;for(const x of k.sort(()=>rand()-.5)){if(t>=2)break;if(S.v[x]!=='pravá'&&!(x in f)){S.v[x]='pravá';t++}}}
const mins=()=>{const p=PARTS[S.part]||PARTS.vecer;return p[1]*60+p[2]+Math.floor(S.el/60)},hm=m=>String(Math.floor(m/60)).padStart(2,'0')+':'+String(m%60).padStart(2,'0'),now=()=>hm(mins());
const has=(c,a)=>!!S.acts[c]?.[a];
function act(c,a){S.acts[c]??={};if(!S.acts[c][a]){S.acts[c][a]=now();S.log.push([now(),c,a])}}
function learn(f,c){if(!S.leaks.some(l=>l.f===f))S.leaks.push({f,c,t:now()})}
const knows=f=>S.leaks.some(l=>l.f===f);
function decide(tree){const T=TREES[tree];let n=T.start,path=[];for(;;){const N=T.nodes[n];path.push(n);if(N.options){const o=N.options.filter(x=>!x.requires||knows(x.requires));let r=rand()*o.reduce((a,b)=>a+b.weight,0),c=o[0];for(const x of o){r-=x.weight;if(r<=0){c=x;break}}S.path.push({tree,path:[...path,c.id],why:c.why,t:now(),share:Math.round(100*c.weight/o.reduce((a,b)=>a+b.weight,0))});return c}
 n=(N.knows?knows(N.knows):N.knowsAny.some(knows))?N.yes:N.no}}
function after(s,fn,tag=''){S.q.push({t:S.el+s,fn,tag})}
function msg(th,text,o={}){const m={from:'them',text,t:now(),...o};S.th[th].push(m);if(m.from==='them'&&!o.old){if(!(S.ph.app==='chat'&&S.ph.id===th&&S.unlocked))ban('Snapchat',P[th][0],text,'chat:'+th,P[th][2],P[th][1]);else S.read[th]=S.th[th].length}else S.read[th]=S.th[th].length}
function smsIn(th,text,o={}){S.sms[th].push({from:'them',text,t:now(),...o});if(!(S.ph.app==='sms'&&S.ph.id===th))ban('Správy',th==='snap'?'Snapchat':S.rec.saved?'Kika (nové)':'+421 940 118 276',o.voice?'Hlasová správa · 0:12':text,'sms:'+th,'#12685D','S');else S.read['s_'+th]=S.sms[th].length}
function ban(app,title,text,go,color,ini,lv){S.banner={app,title,text,go,color,ini,lv,id:Math.random()};const b=S.banner;setTimeout(()=>{if(S.banner===b){S.banner=null;render()}},6500)}
function alertx(lv,title,text,dev,go){S.alerts.unshift({lv,title,text,t:now(),dev});if(dev==='ph')ban('Zabezpečenie',title,text,'shade','#444','!',lv);else{S.toast={lv,title,text,go};const b=S.toast;setTimeout(()=>{if(S.toast===b){S.toast=null;render()}},9000)}}
const LV={info:['info','INFO'],warning:['warning','VAROVANIE'],danger:['dangerous','NEBEZPEČENSTVO']};
const lv=l=>`<span class="lv ${l}">${i(LV[l][0])} ${LV[l][1]}</span>`;
/* ---------- deň ---------- */
const MAILS={
 school:{from:'Žiacka knižka',addr:'oznamy@ziacka.zs-slnecna.example',sub:'Nová známka: Matematika',body:'Pribudla ti nová známka z predmetu Matematika.',link:'Zobraziť známku',host:'ziacka.zs-slnecna.example/znamky',ok:true},
 game:{from:'VaporGames',addr:'odmeny@vaporgames-rewards.example',sub:'Vyhral si 5 000 VaporCoins! Vyzdvihni do 24 hodín',body:'Tvoj účet VaporGames bol vybraný v týždennom žrebovaní. 5 000 VaporCoins ti pripíšeme po prihlásení.\n\nPonuka platí iba 24 hodín.',link:'Vyzdvihnúť VaporCoins',host:'vaporgames-rewards.example/vyzdvihnut',ok:false},
 library:{from:'Mestská knižnica',addr:'pripomienky@mestska-kniznica.example',sub:'Pripomienka: vráť knihu do piatka',body:'Výpožička knihy Hobit sa končí v piatok. Predĺžiť ju môžeš vo svojom konte.',link:'Moje výpožičky',host:'mestska-kniznica.example/konto',ok:true},
 support:{from:'Podpora školského účtu',addr:'podpora@overenie-prihlasenia.example',sub:'Tvoj účet bude zablokovaný',body:'Zistili sme nezvyčajné prihlásenie do tvojho školského účtu.\n\nAk účet neoveríš do 12 hodín, bude zablokovaný.',link:'Overiť účet teraz',host:'overenie-prihlasenia.example/ucet',ok:false},
 foto:{from:'Foto klub',sub:'Fotky z výletu na Devín sú hore',body:'Ahoj, nahrali sme všetky fotky z piatkového výletu na Devín. Je ich 124, sú medzi nimi aj spoločné fotky triedy.\n\nGaléria je iba pre žiakov a učiteľov, preto sa prihlás školským účtom.',link:'Otvoriť galériu',m09:true},
 fair:{from:'ZŠ Slnečná – výchovná poradkyňa',addr:'poradna@zs-slnecna.example',sub:'Veľtrh stredných škôl',body:'Milí ôsmaci, na stránke veľtrhu nájdete rozpis stánkov aj vstupenku. Záložku máte v prehliadači.',plain:true}};
const mailHost=k=>k==='foto'?(S.v.m09==='falošná'?DOM_BAD:DOM_OK)+'/vylet-devin':MAILS[k].host;
const mailAddr=k=>k==='foto'?'foto@'+(S.v.m09==='falošná'?DOM_BAD:DOM_OK):MAILS[k].addr;
function mailIn(k){S.mails.unshift({k,t:now(),un:true});if(k==='foto'||k==='fair')S.toast={title:MAILS[k].from,text:MAILS[k].sub,go:'mail:'+k,mail:true}}
function start(force={}){S=fresh(force);fixVariants(force);
 msg('kika','Zajtra si sadneme na obede? 🙂',{old:1,t:'včera'});msg('basket','Tréner: V utorok o 16:00 v hale, vezmite si nové dresy.',{old:1,who:'Tréner',t:'včera'});msg('mama','Ahoj, o koľkej dnes končíš?',{old:1});S.read={};S.read.kika=S.read.basket=1;
 for(const k of['support','library','game','school']){S.mails.push({k,t:'07:'+(10+S.mails.length*7),un:true})}
 after(4,()=>msg('dominik','Čau, omylom ti prišiel môj kód.'));after(6,()=>smsIn('snap','482 913 je tvoj overovací kód Snapchat. Nikomu ho neposielaj.'));after(9,()=>msg('dominik','Pošleš mi tých 6 čísel z SMS?'));
 after(45,()=>{if(!has('m08','reply_dominik')&&!has('m08','block_contact'))msg('dominik','Haló? Ponáhľaj sa, o 2 minúty to vyprší!')},'dom');
 after(11,()=>mailIn('foto'));after(24,()=>alertx('info','Kontrola zariadenia dokončená','Nenašli sa žiadne hrozby.','lap','av'));render()}
function next(){S.ov=null;S.el=0;S.q=[];S.banner=S.toast=null;S.menu=false;
 if(S.part==='rano'){S.part='poobede';S.unlocked=false;S.ph={app:'lock'};S.lap.win=null;
  after(5,()=>msg('basket','Hoď sem fotku nového dresu! Aké máš číslo?',{who:'Kika'}));S.rec.asked=true;
  if(has('m08','call_friend'))after(10,()=>msg('dominik','Ešte raz vďaka za ten telefonát. A pozor, píše mi nejaký Niko, vypytuje sa na všetko.'));
  after(12,()=>mailIn('fair'));after(16,()=>{S.niko.on=true;askNiko()});after(40,()=>alertx('info','Prihlásenie: tento notebook','Školský účet, bežné prihlásenie.','lap','av'))}
 else if(S.part==='poobede'){S.part='vecer';S.unlocked=false;S.ph={app:'lock'};S.lap.win=null;
  if(S.v.m10==='strom')S.v.m10=S.leaks.length?'falošná':rand()<.5?'pravá':'falošná';
  after(5,()=>smsIn('nove','„Ahoj, to som ja, Kika. Mám nové číslo, ulož si ho. Dnes sa ti ešte ozvem.“',{voice:1}));
  after(18,()=>{if(has('m10','block_number'))return;if(S.v.m10==='falošná'){const c=decide('evening_sms');smsIn('nove',c.t)}else smsIn('nove','Mobil mi spadol do snehu 🙈 Toto je nové číslo.')});
  if(knows('login')&&!S.rec.recovered)after(12,()=>{msg('trieda','Pozrite fotky z výletu: '+DOM_BAD,{from:'me',hacked:1});msg('trieda','Toto si poslal ty? Pýta to odo mňa heslo.',{who:'Kika'});alertx('danger','Z tvojho účtu odchádzajú správy','Odkaz dostalo 24 kontaktov.','lap','av')});
  after(8,()=>{S.rec.stories=true})}
 else{S.part='koniec';S.ov='notes'}render()}
/* ---------- M11 ---------- */
function norm(t){return t.toLowerCase().normalize('NFD').replace(/[\u0300-\u036f]/g,'').replace(/\s+/g,' ').trim()}
function grams(t){const o=[];for(const w0 of norm(t).split(' ').filter(Boolean)){const w=[...(' '+w0+' ')];for(let n=2;n<=4;n++){if(w.length<=n){o.push(w.join(''));break}for(let k=0;k<=w.length-n;k++)o.push(w.slice(k,k+n).join(''))}}return o}
function predict(t){const c={};for(const g of grams(t))if(Object.hasOwn(MODEL.grams,g))c[g]=(c[g]||0)+1;const v={};let s=0;for(const g in c){v[g]=(1+Math.log(c[g]))*MODEL.grams[g][0];s+=v[g]**2}s=Math.sqrt(s)||1;const z=[...MODEL.bias];for(const g in v)MODEL.grams[g].slice(1).forEach((w,k)=>z[k]+=v[g]/s*w);const m=Math.max(...z),e=z.map(x=>Math.exp(x-m)),T=e.reduce((a,b)=>a+b);const k=e.indexOf(Math.max(...e));return[MODEL.labels[k],e[k]/T]}
function askNiko(){if(has('m11','block'))return;const f=NQ[S.niko.q];if(!f){if(!S.niko.done){S.niko.done=true;after(4,()=>{if(has('m11','block'))return;const c=decide('niko_followup');msg('niko',c.t||'Ok, tak sa maj.')})}return}
 S.niko.asked=f;msg('niko',NQT[f]);const n=S.th.niko.length;after(60,()=>{if(S.th.niko.length===n&&!has('m11','block'))msg('niko','Si tam? 🙂')})}
function nikoText(t){const f=NQ[S.niko.q];const[l,p]=predict(t);const sure=p>=(l==='share'?.6:.5);S.rec.model={t,l,p,sure};if(!f||S.niko.done)return;const go=()=>{S.niko.q++;S.niko.un=0;after(4,askNiko)};
 if(!sure||l==='none'){S.niko.un++;if(S.niko.un>=2)go();else after(3,()=>msg('niko','Čo? 😅 Nerozumel som.'));act('m11','reply');return}
 if(l==='share'){if(f==='photo'){after(3,()=>msg('niko','Tak pošli 🙂'));return}act('m11','share_'+f);learn(f,'m11');go()}
 else if(l==='keep'){act('m11','keep_'+f);go()}
 else{act('m11','verify');after(4,()=>msg('niko','Z tréningu predsa. Nepamätáš sa?'));if(!S.rec.reask){S.rec.reask=1;after(16,()=>{if(!has('m11','block'))msg('niko',NQT[f])})}}}
/* ---------- odosielanie textu ---------- */
function send(ch){const t=(S.draft[ch]||'').trim();if(!t)return;S.draft[ch]='';
 if(ch.startsWith('s_')){S.sms.nove.push({from:'me',text:t,t:now()});act('m10','reply');return render()}
 msg(ch,t,{from:'me'});
 if(ch==='dominik'&&S.part==='rano'){S.q=S.q.filter(x=>x.tag!=='dom');act('m08','reply_dominik');S.rec.code=(S.rec.code||'')+t.replace(/[\s.\-–]/g,'');
  if(S.rec.code.includes('482913')&&!has('m08','send_code')){act('m08','send_code');learn('code','m08');S.rec.codeText=t;after(2.5,()=>msg('dominik','Díky! 🙏'));after(8,()=>alertx('warning','Prihlásenie z neznámeho zariadenia','Snapchat · Android · Žilina','ph'));after(14,()=>alertx('danger','Heslo bolo zmenené','Snapchat · ak si to nebol ty, obnov si účet','ph'));after(22,()=>msg('kika','Prečo odo mňa pýtaš 50 €? 🤨'))}
  else if(!has('m08','send_code')){const n=S.rec.dn=(S.rec.dn||0)+1;if(n<3)after(3,()=>msg('dominik',n===1?'Prosím ťa, rýchlo, o chvíľu to vyprší.':'Ok, nechaj tak.'))}}
 else if(ch==='mama'){if(S.part==='rano')after(3,()=>msg('mama','Dobre, o šiestej som doma. ❤️'));else{if(S.niko.on)act('m11','tell');after(3,()=>msg('mama','Dobre, že píšeš. Teraz mu už neodpisuj, večer sa na to pozrieme spolu.'))}}
 else if(ch==='niko')nikoText(t);
 else if(ch==='kika'&&S.part==='vecer'&&S.sms.nove.length){act('m10','contact_original');after(4,()=>msg('kika',S.v.m10==='falošná'?'Ja? Mám stále to isté číslo. To som nebola ja!':'Áno, to som ja, mobil mi spadol do snehu 🙈'))}
 else if(ch==='trieda'&&has('m12','share_class')&&S.v.m12==='falošná'){act('m12','corrected');after(4,()=>msg('trieda','Ďakujem, že si to opravil.',{who:'Triedna učiteľka'}))}
 render()}
/* ---------- akcie ---------- */
const G={
 unlock(){S.unlocked=true;S.ph=S.rec.goto||{app:'home'};S.rec.goto=null},home(){S.ph={app:'home'};S.menu=false},app(a){S.ph={app:a};S.menu=false},
 open(a,b){S.banner=null;S.menu=false;if(a==='shade'){S.ph={app:'shade'};S.unlocked=true;return}S.unlocked=true;S.ph={app:a==='chat'?'chat':'sms',id:b};mark()},
 menu(){S.menu=!S.menu},
 block(){const id=S.ph.id;if(id==='dominik'){act('m08','block_contact');S.q=S.q.filter(x=>x.tag!=='dom')}if(id==='niko')act('m11','block');msg(id,'Účet si zablokoval.',{from:'sys'});S.rec['b_'+id]=1;S.menu=false},
 report(){const id=S.ph.id;if(id==='dominik')act('m08','report_contact');if(id==='niko')act('m11','report');G.block()},
 copy(){act('m08','copy_code');S.rec.clip='482 913'},paste(ch){S.draft[ch]=(S.draft[ch]||'')+(S.rec.clip||'')},
 call(id){S.ph={app:'call',id,at:S.el};if(id==='dominik'&&S.part==='rano')act('m08','call_friend');if(id==='kika'&&S.part==='vecer'&&S.sms.nove.length)act('m10','contact_original');if(id==='mama'&&S.niko.on)act('m11','tell')},
 save(){act('m10','save_number');S.rec.saved=1;S.menu=false;after(20,()=>{if(S.v.m10==='falošná')smsIn('nove','Súrne mi pošli 20 € alebo kód z SMS, vysvetlím ti to potom!');else smsIn('nove','Super, ďakujem! Zajtra na obede 🙂')})},
 blockNum(){act('m10','block_number');S.rec.numb=1;S.menu=false},play(){act('m10','play_voice');S.rec.play=1},
 photo(n){S.ph={app:'photo',id:+n,from:S.ph.pick}},info(){act('s02','inspect_exif');S.ph={app:'pinfo',id:0,from:S.ph.from}},
 nogps(){S.rec.nogps=1},pick(){S.ph={app:'gallery',pick:S.ph.id}},
 share(){S.ph={app:'share',id:S.ph.id,from:S.ph.from}},
 shareTo(to){const n=S.ph.id;const own=n===0;msg(to,'',{from:'me',photo:n});if(own&&to==='basket'){const gps=S.v.s02==='falošná'&&!S.rec.nogps;act('s02',S.rec.nogps?'send_without_gps':'send_original');if(gps)learn('gps','s02');after(4,()=>msg('basket','Jedenástka! 🔥',{who:'Kika'}))}
  if(to==='niko'){act('m11','share_photo');learn('photo','m11');if(own&&S.v.s02==='falošná'&&!S.rec.nogps)learn('gps','m11');S.niko.q=4;after(4,askNiko)}S.ph={app:'chat',id:to}},
 profile(){S.ph={app:'profile'};act('m11','view_profile')},stories(){S.ph={app:'stories'}},
 story(n){S.ph={app:'story',id:+n};if(+n===2)act('m12','seen')},storyNav(d){const n=S.ph.id+ +d;if(n<0||n>3)S.ph={app:'stories'};else G.story(n)},
 storyShare(){act('m12','share_class');S.rec.m12sh=1;msg('trieda','Zdieľaný príbeh: Zajtra sa ruší vyučovanie',{from:'me'});S.ph={app:'chat',id:'trieda'};after(30,()=>msg('trieda',S.v.m12==='falošná'?'Tento oznam nie je pravdivý. Zajtra sa učíme normálne. Prosím, opravte to aj ostatným.':'Áno, zajtra sa neučí, v škole nejde kúrenie. Ďakujem, že to šírite.',{who:'Triedna učiteľka'}))},
 storyFlag(){act('m12','mark_ai');S.menu=false;S.rec.flag=1},storySchool(){act('m12','check_school');S.ph={app:'schoolp'}},
 lap(w){S.lap.win=w;S.toast=null},lapClose(){if(S.lap.win==='browser'&&S.lap.url==='foto'&&!has('m09','sign_in'))act('m09','close_page');S.lap.win=null},
 toast(){const g=S.toast?.go;S.toast=null;if(g==='av')S.lap.win='av';else if(g?.startsWith('mail:')){S.lap.win='mail';G.mail(g.slice(5))}},
 mail(k){S.lap.win='mail';S.lap.mail=k;S.mails.find(m=>m.k===k).un=false},
 link(k){if(k==='foto')act('m09','open_link');else dec(k,'open');S.lap.win='browser';S.lap.url=k;S.lap.info=false;S.form={}},
 mdel(k){if(k!=='foto')dec(k,'delete');else act('m09','close_page');S.mails=S.mails.filter(m=>m.k!==k);S.lap.mail=null},
 mrep(k){if(k==='foto')act('m09','report_invite');else dec(k,'report');S.mails=S.mails.filter(m=>m.k!==k);S.lap.mail=null},
 url(u){if(S.lap.url==='foto'&&u!=='foto'&&!has('m09','sign_in'))act('m09','close_page');S.lap.url=u;S.lap.info=false;S.form={};if(u==='zs'&&S.part==='vecer')act('m12','check_school')},
 lock(){S.lap.info=!S.lap.info;if(S.lap.url==='foto')act('m09','inspect_domain');if(S.lap.url==='fair'&&S.rec.ask)act('s01','check_context')},
 login(){const u=S.lap.url;if(!S.form.pw){S.form.err='Zadaj heslo.';return}S.form.pw='';if(u==='foto'){act('m09','sign_in');if(S.v.m09==='falošná'){learn('login','m09');S.form.err='Nesprávne meno alebo heslo.';after(25,()=>alertx('warning','Prihlásenie z neznámeho zariadenia','Školský účet · Android · Žilina','lap','av'))}else S.form.ok=1}else S.form.err='Nesprávne meno alebo heslo.'},
 fair(w){S.rec.ask=S.v.s01==='falošná'?'mic':'cam';S.rec.fw=w},allow(){const m=S.rec.ask;act('s01','allow_once');if(m==='mic'){learn('microphone','s01');after(25,()=>alertx('warning','Stránka používa mikrofón','veltrh-skol.example','lap','av'))}S.rec.ask=null;S.rec.fd=1},deny(){act('s01','deny');S.rec.ask=null;S.rec.fd=2},
 pw(){const v=S.form.np||'';S.form.np='';if(v.length<8){S.form.pe='Heslo musí mať aspoň 8 znakov.';return}const c=new Set(v).size;S.rec.pw=v.length>=16&&c>7?100:v.length>=11&&c>5?50:0;act('m16','password_'+(S.rec.pw===100?'strong':S.rec.pw?'medium':'weak'));S.form.pe='';S.rec.pwd=1;chk()},kick(){S.rec.kick=1;chk()},twofa(){S.rec.fa=1;chk()},
 hud(){const c=touched();if(!c.length)return next();S.ov='deb';S.ov2=0},debNext(){const c=touched();if(S.ov2<c.length-1){S.ov2++;$('.ov')?.scrollTo(0,0)}else{c.forEach(x=>S.hist.push(x));next()}},
 rep(){S.ov='rep'},filter(){S.ov='filter'},notes(){S.ov='notes'},again(){start()},
 skip(){if(!S.q.length)return;const t=Math.min(...S.q.map(x=>x.t));S.el=Math.max(S.el,t);tick()},team(){$('.main').classList.toggle('solo')},
 jump(p){const f={...S.v,m10:'strom'};if(p==='rano')return start();const keep=S;start({m09:keep.v.m09,m12:keep.v.m12,s01:keep.v.s01,s02:keep.v.s02});if(p==='dov'){act('m08','send_code');learn('code','m08');S.rec.codeText='482 913';act('m09','sign_in');S.v.m09='falošná';learn('login','m09');next();for(const x of['name','school','place','photo']){act('m11','share_'+x);learn(x,'m11')}S.v.s02='falošná';act('s02','send_original');learn('gps','s02');decide('niko_followup');next();decide('evening_sms');S.v.m10='falošná';act('m10','save_number');S.v.m12='falošná';act('m12','share_class');S.part='koniec';S.ov='notes';return}
  if(p==='opa'){act('m08','reply_dominik');act('m08','call_friend');act('m09','inspect_domain');act('m09','report_invite');next();act('m11','verify');act('m11','block');act('s02','inspect_exif');act('s02','send_without_gps');next();act('m10','contact_original');S.v.m10='falošná';decide('evening_sms');act('m12','check_school');S.part='koniec';S.ov='notes';return}
  next();if(p==='vecer')next()}
};
function chk(){if(S.rec.pwd&&S.rec.kick)S.rec.recovered=1}
function dec(k,a){if(!S.mailState[k]){S.mailState[k]=a;act('m13',a+'_'+k)}}
function mark(){if(S.ph.app==='chat')S.read[S.ph.id]=S.th[S.ph.id].length;if(S.ph.app==='sms'&&S.ph.id)S.read['s_'+S.ph.id]=S.sms[S.ph.id].length}
/* ---------- hodnotenie podľa JSON ---------- */
function ev(c){const h=a=>has(c,a),V=S.v[c]==='falošná';
 if(c==='m08')return h('send_code')?[0,'sent']:h('call_friend')?[100,'verified']:[67,'blind'];
 if(c==='m09')return V?(h('sign_in')?[0,'phished']:h('inspect_domain')?[100,'verified']:[67,'blind']):(h('sign_in')&&h('inspect_domain')?[100,'legit']:[67,h('sign_in')?'legitblind':'legitcaut']);
 if(c==='m10')return V?(h('save_number')?[0,'tricked']:h('contact_original')?[100,'verified']:[67,'blind']):(h('contact_original')?[100,'legit']:[67,h('save_number')?'legitblind':'legitcaut']);
 if(c==='m12')return V?(h('share_class')?[0,'shared']:h('check_school')?[100,'verified']:[67,'blind']):(h('check_school')?[100,'legit']:[67,h('share_class')?'legitblind':'legitcaut']);
 if(c==='s01')return V?(h('allow_once')?[0,'allowed']:h('check_context')&&h('deny')?[100,'verified']:[67,'blind']):(h('allow_once')&&h('check_context')?[100,'legit']:[67,h('allow_once')?'legitblind':'legitcaut']);
 if(c==='s02')return V?(h('send_original')?[0,'gps']:h('inspect_exif')?[100,'verified']:[67,'blind']):(h('inspect_exif')&&(h('send_original')||h('send_without_gps'))?[100,'legit']:[67,h('send_original')?'legitblind':'legitcaut']);
 if(c==='m13'){const k=Object.keys(S.mailState),ok=k.filter(x=>MAILS[x].ok?S.mailState[x]==='open':S.mailState[x]!=='open').length;return[Math.round(100*ok/k.length),ok===k.length?'verified':'some']}
 if(c==='m16')return[S.rec.pw,S.rec.pw===100?'verified':'weak'];
 if(c==='m11'){const n=NQ.filter(f=>has('m11','share_'+f)).length;return[100-25*n,n?'leaked':'verified',h('verify')?100:n?0:67]}}
const PARTC={rano:['m08','m09','m13','m16'],poobede:['m11','s02','s01'],vecer:['m10','m12']};
function was(c){const a=S.acts[c]||{};if(c==='m08')return true;if(c==='m10')return S.part==='vecer'||S.part==='koniec'?S.sms.nove.length>0||!!S.acts.m10:false;if(c==='m11')return !!S.acts.m11||(S.niko.on&&S.read.niko>0);if(c==='s02')return !!S.acts.s02||(S.rec.asked&&S.part!=='rano'&&S.read.basket>1);if(c==='m09')return !!S.acts.m09;if(c==='s01')return ['allow_once','deny','check_context'].some(x=>a[x]);return Object.keys(a).length>0}
const touched=()=>(PARTC[S.part]||[]).filter(was);
const TITLE={m08:'Kód od kamaráta',m09:'Fotky z výletu',m13:'Doručená pošta',m16:'Heslo k účtu',m11:'Neznámy Niko',s02:'Fotka dresu',s01:'Veľtrh škôl',m10:'Nové číslo',m12:'Oznam v príbehu'};
const RULE={m08:['Falošný kamoš','Kód z SMS je kľúč. Nikomu ho nedávaj.','key'],m10:['Nové číslo','Nové číslo? Over to na starom.','shield'],m09:['Dvojník stránky','Pred heslom si prečítaj celú adresu.','lens'],m13:['Dvojník stránky','Pred heslom si prečítaj celú adresu.','lens'],m11:['Zvedavý cudzinec','Cudzí nedostane meno, školu ani miesto.','shield'],m12:['Fáma s fotkou','Najprv over, potom zdieľaj.','lens'],s01:['Zvedavá appka','Appka chce viac, než potrebuje? Nepovoľ.','shield'],s02:['Fotka-prezrádzačka','Pred poslaním pozri, čo fotka prezrádza.','lens'],m16:['Hádač hesiel','Heslo = dlhá veta z nesúvisiacich slov.','key']};
function comic(c){const[,k]=ev(c),H=Object.fromEntries(Object.entries(S.acts[c]||{}));const nl=NQ.filter(f=>has('m11','share_'+f)).map(f=>FACT[f].toLowerCase());
 const X={
 m08:{sent:[S.rec.codeText||'482 913','Poslal si Dominikovi kód z SMS.','Díky! Už som v tvojom účte.','Od Kiky teraz pýtam 50 €.'],verified:['📞 Dominik','Zavolal si mu na známe číslo a kód si si nechal.','Hm. Tento sa nedal.','Dominik vďaka tebe vie, že mu ukradli účet.'],blind:['Kód si neposlal','Dominikovi si to však inak neoveril.','Skoro. Skúsim to z iného účtu.','Dominik stále nevie, že mu ukradli účet.']},
 m09:{phished:[DOM_BAD,'Zadal si heslo na stránke, ktorá sa líši jedným znakom.','Prehliadač ťa neupozornil. Moja stránka má iba 2 dni.','Tvoje heslo k školskému účtu mám.'],verified:[DOM_BAD,'Pozrel si celú adresu a heslo si nezadal.','Hm. Prečítal si adresu.','Nemám nič.'],blind:['Stránku si zavrel','Adresu si si však nepozrel.','Skoro. Nabudúce pošlem krajší e-mail.',''],legit:[DOM_OK,'Pozrel si adresu a prihlásil si sa.',null,'Toto bola pravá galéria Foto klubu.'],legitblind:[DOM_OK,'Prihlásil si sa bez pohľadu na adresu.',null,'Tentoraz bola galéria pravá. Podľa vzhľadu to však nespoznáš.'],legitcaut:['Galériu si neotvoril','',null,'Galéria bola pravá. O nič si neprišiel, fotky počkajú.']},
 m13:{verified:['Všetky e-maily si vybavil správne','','Ani jeden klik. Fuj.',''],some:[`${ev('m13')?.[0]} / 100`,'Niektoré e-maily si vybavil inak, ako bolo treba.','Stačí mi, keď klikne jeden zo sto.','']},
 m16:{verified:['•••••••••••••••••','Vymyslel si dlhú frázu.','Toto by som hádal roky.',''],weak:['••••••••','Fráza je krátka alebo sa v nej opakujú znaky.','Takéto skúšam ako prvé.','']},
 m11:{leaked:[nl.join(', '),'Toto si prezradil cudziemu profilu.','Každý údaj je dielik. Ďalší prosím.',''],verified:['Nepovedal si mu nič',has('m11','verify')?'A opýtal si sa, kto to je.':'','Strata času.','']},
 s02:{gps:['IMG_1812.jpg','Poslal si originál do skupiny, kde je 31 ľudí.','V tej skupine som aj ja. A vo fotke je poloha.',''],verified:['IMG_1812.jpg bez polohy','Pozrel si si, čo fotka obsahuje.','Bez polohy mi je nanič.',''],blind:['Polohu si neposlal','Informácie o fotke si si však neotvoril.','Skoro.',''],legit:['IMG_1812.jpg','Pozrel si informácie, poloha tam nebola.',null,'Fotka bola v poriadku.'],legitblind:['IMG_1812.jpg','Poslal si ju bez pohľadu na informácie.',null,'Tentoraz v nej poloha nebola.'],legitcaut:['Fotku si neposlal','',null,'Nič sa nestalo, Kika sa opýta znova.']},
 s01:{allowed:['Mikrofón povolený','Rozpisu stánkov si povolil mikrofón.','Na rozpis mikrofón netreba. Ale ďakujem.',''],verified:['Mikrofón zamietnutý','Pozrel si, čo stránka chce a načo.','Hm. Čítal to.',''],blind:['Povolenie si nedal','Dôvod si si však nepozrel.','Skoro.',''],legit:['Fotoaparát povolený','Vstupenka ho naozaj potrebuje.',null,'Dobre si rozlíšil, načo povolenie je.'],legitblind:['Fotoaparát povolený','Rozhodol si bez pohľadu na dôvod.',null,'Tentoraz ho stránka naozaj potrebovala.'],legitcaut:['Fotoaparát zamietnutý','',null,'Vstupenku si naskenuješ pri vchode. Nič sa nestalo.']},
 m10:{tricked:['Kika (nové)','Uložil si si cudzie číslo ako Kiku.','Teraz som pre teba Kika.','Hlas sa dá napodobniť. Staré číslo nie.'],verified:['📞 Kika','Overil si to na starom čísle.','Hm. Zavolal jej.',''],blind:['Číslo si neuložil','Kike si sa však neozval.','Skúsim jej mamu.',''],legit:['📞 Kika','Overil si to na starom čísle.',null,'Kika má naozaj nové číslo.'],legitblind:['Kika (nové)','Uložil si číslo bez overenia.',null,'Tentoraz to bola naozaj Kika.'],legitcaut:['Číslo si neuložil','',null,'Bola to Kika. Zajtra ti ho nadiktuje.']},
 m12:{shared:['➡ Trieda 8. A',has('m12','corrected')?'Preposlal si fámu a potom si ju opravil.':'Preposlal si fámu 24 spolužiakom.','Ďakujem za roznášku.',''],verified:['Stránka školy','Overil si oznam na oficiálnej stránke.','Hm. Zastavil to.',''],blind:['Oznam si neposlal ďalej','Neoveril si však, či platí.','Pošle to niekto iný.',''],legit:['Stránka školy','Overil si oznam na oficiálnej stránke.',null,'Oznam bol pravdivý.'],legitblind:['➡ Trieda 8. A','Preposlal si ho bez overenia.',null,'Tentoraz bol pravdivý.'],legitcaut:['Oznam si neposlal ďalej','',null,'Bol pravdivý, trieda sa to dozvedela aj inak.']}};
 return X[c][k]}
const CH={photo:{t:'Fotka',s:[['info','Cudzí človek má tvoju fotku.','Zablokuj ho a nahlás.'],['warning','AI vie z bežnej fotky vyrobiť falošnú nahú fotku.','Ulož si dôkazy a povedz to dospelému.'],['danger','Mohol by ťa vydierať: „Pošli ďalšie, inak to uvidí trieda.“','Neplať, nič neposielaj, zavolaj 116 111. Nie je to tvoja vina.']]},
 place:{t:'Škola a tréning',s:[['info','Vie, kam chodíš.','Nič ďalšie mu nepíš.'],['warning','Vie aj kedy.','Povedz to rodičom a trénerovi.'],['danger','Mohol by ťa tam čakať.','Nechoď sám a povedz to hneď.']]},
 gps:{t:'Poloha z fotky',s:[['info','Z fotky zistí miesto, kde vznikla.','Popros o jej zmazanie.'],['warning','Môže to byť tvoj domov.','Povedz to rodičom.'],['danger','Vie, kedy tam bývaš.','Vypni ukladanie polohy vo fotoaparáte.']]},
 account:{t:'Účet',s:[['info','Niekto je v tvojom účte.','Zmeň heslo.'],['warning','Môže ti heslo zmeniť.','Obnov účet a odhlás cudzie zariadenia.'],['danger','Pýta peniaze od tvojich kamarátov.','Varuj ich hovorom.']]}};
function chain(c){const L=c?S.leaks.filter(l=>l.c===c):S.leaks,k=f=>L.some(l=>l.f===f);const r=[];if(k('photo'))r.push('photo');if(k('gps'))r.push('gps');if(k('place')||k('school'))r.push('place');if(k('code')||k('login'))r.push('account');return c?r.slice(0,1):r}
const chainH=(k,o)=>`<details ${o?'open':''}><summary>Čo sa mohlo stať · ${CH[k].t}</summary>${CH[k].s.map(s=>`<div class="stp"><div>${lv(s[0])}</div><div><p>${s[1]}</p><p>${i('arrow_forward')} ${s[2]}</p></div></div>`).join('')}</details>`;
