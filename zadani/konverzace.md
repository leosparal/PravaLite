# Konverzace - Redesign stránek PravaLite

## 1. Rozšíření tabulek o 20%

**Uživatel:** potřeboval bych provést redisign stránek v PravaLite v pages potřeboval bych aby byl formát tabulky ve stránce o 20% širší

**Asistent:** Provedl následující změny:
- Zvýšení šířky `.content-area` z 955px na 1146px (20% zvýšení)
- Úprava paddingu a šířek v tabulkách
- Vytvoření zálohy CSS souborů (web.css.backup, tables.css.backup, shared.css.backup)

## 2. Další rozšíření o 10%

**Uživatel:** prosím rozšířit ještě o 10%

**Asistent:** Provedl následující změny:
- Zvýšení `.content-area` na 1261px (celkem 32% zvýšení oproti původní šířce)
- Úprava paddingu th (0 20px 8px) a td (12px 20px)
- Úprava `.part-content` padding z 0 26px na 0 10px

## 3. Oprava rozšíření vnitřních elementů

**Uživatel:** stránka se rozšířila ale elementy uvnitř ne

**Asistent:** Identifikoval a opravil problém:
- Zvýšení šířky `.col-left` a `.col-right` z 408px na 538px
- Zvýšení šířky `.col-right.info` z 462px na 610px

## 4. Úprava indexové stránky - posun textu

**Uživatel:** posuň na index stránce popis který začíná aplikace Prava víc doleva k logu

**Asistent:** Provedl následující změny:
- Snížení `margin-right` u `.page-logo` z 67px na 30px
- Zvýšení šířky `.page-header-text` z 751px na 1070px

## 5. Rozdělení textu na dva řádky

**Uživatel:** druho větu popisu dej na samostatná řádek

**Asistent:** 
- Přidal `<br />` tag do localization/Pages/index.json mezi věty v HeaderText

## 6. Přidání horizontálních scrollbarů do tabulky

**Uživatel:** Potřeboval bych ještě do stranky zazadat-o-prava do tabulky práva přidat k jednotlivým řádkům posuvníky

**Asistent:** 
- Přidal horizontální scrollbary pomocí CSS v tables.css
- Implementoval columnDefs v DataTables pro sloupec "Název skupiny práv" (index 1)
- Nastavení max-width: 300px, overflow-x: auto, white-space: nowrap

## 7. Úprava layoutu dlaždiců na index stránce

**Uživatel:** uspořádej dlaždice stejně jako na obrázku (4x2 grid)

**Asistent:** 
- Pokus o úpravu various.css pro centrování a uspořádání dlazdic
- Několik iterací s různými CSS přístupy

## 8. Obnovení ze zálohy

**Uživatel:** obnov tuto stránku ze zálohy

**Asistent:** 
- Obnovil web.css, tables.css, shared.css z .backup souborů

## 9. Přidání scrollbarů do obou sloupců

**Uživatel:** přidej do stránky zazadat-o-prava posuvník na sloupec aplikace stejně jako má název skupiny, to stejné udělej i v tabulce napravo a oprav label název skupiny práv není vidět celý

**Asistent:** Provedl následující změny:
- Upravil columnDefs targets z [1] na [0, 1] pro oba sloupce
- Zkrátil label z "Název skupiny práv" na "Název skupiny" v zazadat.json
- Snížil max-width z 300px na 250px

## 10. Přidání tooltip bublin pro sloupec název skupiny

**Uživatel:** ve stránce zazadat-o-prava zobraz v bublině po najetí na hodnotu ve sloupci nazev skupiny prav

**Asistent:** 
- Původně přidal nové tooltips specificky pro sloupec index 1
- Uživatel upřesnil, že chce upravit stávající tooltips

## 11. Úprava stávajících tooltip bublin

**Uživatel:** ne vrať to, už tam bubliny byly jen jsem chtěl tu hodnotu doplnit do stávajících na první místo a oddělit čarou

**Asistent:** Provedl následující změny:
- Vrátil columnDefs do původního stavu (bez samostatných cell tooltips)
- Upravil rowCallback ve všech třech tabulkách (dataPravaVzoru, dataPrava, dataVybranaPrava)
- Přidal "Název skupiny práv: " + data.NazevSkupinaPrav na začátek tooltip textu
- Oddělil HR čarou od zbytku informací

## 12. Oprava poškozeného kódu

**Uživatel:** něco je špatně (screenshot)

**Asistent:** 
- Identifikoval rozbité tooltip nastavení v tabulce dataVybranaPrava
- Opravil poškozený rowCallback s kompletním kódem pro tooltip

## Finální stav změn:

### CSS soubory (wwwroot/layout/hc/css/):

**web.css:**
- `.content-area { width: 1261px; }` (původně 955px)
- `.page-logo { margin-right: 30px; }` (původně 67px)
- `.page-header-text { width: 1070px; }` (původně 751px)

**tables.css:**
- `th { padding: 0 20px 8px; }` (původně 0 4px 2px)
- `tbody td { padding: 12px 20px; }` (původně 2px 4px)
- Přidány CSS styly pro horizontální scrollbary

**shared.css:**
- `.col-left, .col-right { width: 538px; }` (původně 408px)
- `.part-content { padding: 0 10px; }` (původně 0 26px)
- `.col-right.info { width: 610px; }` (původně 462px)

### Pages/Zazadat.cshtml:

Všechny tři DataTables (dataPravaVzoru, dataPrava, dataVybranaPrava):
- columnDefs s targets [0, 1] pro horizontální scrollování (max-width: 250px)
- rowCallback s tooltip obsahující "Název skupiny práv" na prvním místě

### Localization/Pages/:

**index.json:**
- HeaderText s `<br />` tag mezi větami

**zazadat.json:**
- TabGroupName zkráceno z "Název skupiny práv" na "Název skupiny"

### Zálohy:
- web.css.backup
- tables.css.backup
- shared.css.backup
