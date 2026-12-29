# Instanciranje modelov v Unityju

**RRI · Geometrija in sredstva · Lazar Ilic**

Ali za gozd s 100 smrekami potrebujemo 100 kopij podatkov o obliki drevesa? V tem poskusu lahko med delovanjem igre zamenjamo način shranjevanja geometrije. Pri tem ostanejo položaji, zasuki in videz dreves enaki.

![100 smrek z eno skupno mrežo v oknu Game](docs/unity-1.png)

*Skupna mreža v Unityju. Vseh 100 smrek uporablja istih 36 oglišč.*

## Zagon in preizkus

1. Prenesi projekt prek **Code → Download ZIP** in razširi arhiv.
2. V Unity Hub izberi **Add → Add project from disk** in odpri mapo, ki vsebuje `Assets`, `Packages` in `ProjectSettings`. Projekt je pripravljen za Unity 6 (6000.0.85f2) z vgrajenim izrisovalnikom.
3. V oknu **Project** dvoklikni `Assets/Gozd.unity`, nato pritisni **Play** in odpri zavihek **Game**. Skripta sama nastavi kamero in ustvari gozd. Priporočena ločljivost je 1280 × 720.
4. Preberi število mrež, klikni **Loči mreže** in primerjaj števce. Z gumbom **Deli mrežo** se vrneš v začetno stanje. Vsak preklop se zabeleži tudi v konzoli.
5. Če datoteka `docs/unity-1.png` še ne obstaja, jo urejevalnik ustvari ob zagonu igre. Gumb **Shrani posnetek** zajame trenutni način. Pri ločenih mrežah nastane `docs/unity-100.png`.

## Zakaj Unity

Unity loči objekt v sceni (`GameObject`) od podatkov o njegovi obliki (`Mesh`). To omogoča preprost poskus, pri katerem spremenimo samo povezavo med objektom in mrežo. Vsako smreko lahko premaknemo ali zasukamo neodvisno od drugih, čeprav vse uporabljajo isto geometrijo.

## Kako je narejen poskus

[Forest.cs](Assets/Forest.cs) sestavi smreko iz štirih odprtih stožcev. Eden predstavlja deblo, trije pa krošnjo. Vsak ima osem oglišč na obodu in eno na vrhu. [Senčilnik](Assets/Resources/Facets.shader) osenči posamezne ploskve glede na njihovo usmerjenost.

Metoda `Instantiate` ustvari 100 primerkov modela. Ostanek pri deljenju indeksa z 10 določa stolpec, celoštevilski količnik pa vrstico. Razmik med sosedoma je dve enoti. Vsako naslednje drevo je zasukano za dodatnih 37° okoli navpične osi.

V začetnem stanju vseh 100 komponent `MeshFilter` prek `sharedMesh` kaže na isto mrežo. Ob preklopu prvo drevo obdrži izvirnik, preostalih 99 dobi svoje kopije mreže. Vsa drevesa ves čas uporabljajo isti material. Ob vrnitvi skripta odstrani dodatne mreže.

[Travnata podlaga](Assets/TerrainTile.cs) je ločena od dreves. Senčilnik na travi ustvari poenostavljene sence glede na razmik med smrekami. Podlaga je namenjena prikazu in je izključena iz meritev geometrije dreves.

## Rezultati preizkusa v Unityju

![Po preklopu ima vsaka smreka svojo mrežo](docs/unity-100.png)

*Po preklopu se število mrež poveča na 100, gozd pa ostane enak.*

V načinu Play v Unityju 6000.0.85f2 je preizkus v obeh načinih potrdil 100 različnih položajev in en skupen material. Po ponovnem preklopu na skupno mrežo je bilo v uporabi spet 36 oglišč. Preizkus je zajel komponente `MeshFilter` v sceni in seštel oglišča različnih mrež ter trikotnike vseh dreves.

Za prikaz v oknu Game skripta prešteje različne identifikatorje mrež z uporabo `GetInstanceID()` in množice `HashSet<int>`. Število shranjenih oglišč izračuna iz števila različnih mrež in števila oglišč ene smreke.

| Način | Drevesa | Različne mreže | Oglišča v mrežah | Trikotniki dreves |
|---|---:|---:|---:|---:|
| Skupna mreža | 100 | 1 | 36 | 3.200 |
| Ločene mreže | 100 | 100 | 3.600 | 3.200 |

Skupna mreža prihrani 3.564 zapisov oglišč oziroma 99 %. V obeh primerih je v sceni 100 objektov s po 32 trikotniki. Razlika v številu zapisov zato ne pomeni 99 % manjše skupne porabe pomnilnika ali hitrejšega izrisa. Za takšno oceno bi morali izmeriti porabo pomnilnika in čas izrisa s profilerjem. Poskus tudi ne meri združevanja izrisnih klicev z GPU instancingom.

Skupna mreža ima omejitev. Če spremenimo položaj oglišča v skupni mreži, se spremenijo vsa drevesa. Če želimo na primer odlomiti vrh samo eni smreki, je smiselno kopirati le njeno mrežo. Za spremembo višine celotnega drevesa zadostuje prilagoditev njegovega `Transform.localScale`.

## Primeri uporabe

- **Gozd** – ista drevesa različno zasukamo in povečamo.
- **Mesto** – vzdolž cest postavimo ulične svetilke.
- **Stadion** – sedeže razporedimo po tribunah.
- **Dirkalna igra** – ob ovinkih ponovimo varnostne ograje.
- **Platformna igra** – kovancem dodelimo skupno obliko, vsakega pa lahko poberemo posebej.
- **Skladišče** – enake zaboje zložimo na različne police.
- **Strategija** – na igralno polje postavimo več enot iste vrste z neodvisnim premikanjem.
