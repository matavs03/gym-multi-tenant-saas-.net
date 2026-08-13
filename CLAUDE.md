# Teretane — Multi-tenant SaaS

Projekat za fakultet: multi-tenant SaaS sistem za teretane (fitness objekte), u **.NET 10**.
Više teretana koristi isti sistem i istu bazu, ali su podaci međusobno izolovani.

Isključivo **backend** projekat — testira se preko Postmana (front nije obavezan).

---

## Ključni koncept: multi-tenancy

- **Tenant = Teretana.** Teretana je jedinica izolacije podataka.
- **Diskriminator = `TeretanaId`.** Stoji kao kolona na svakom entitetu **osim** na samoj `Teretana`.
- Registruje se kao **global query filter** u EF Core `DbContext`-u, tako da svaki upit
  automatski vraća samo podatke tenant-a u čijem se kontekstu izvršava — ne piše se
  ručno `.Where(x => x.TeretanaId == ...)` u svakom upitu.
- **Član nije tenant** — pripada tenant-u. Zato **isti email može nezavisno da postoji u
  više teretana**: svaki upis člana vezan je za svoj `TeretanaId`, pa su isti čovek u dve
  teretane dva odvojena `Clan` reda. Unique constraint na email je složeni
  `(TeretanaId, Email)`, a ne samo `Email`.

Profesorka je odobrila model i potvrdila da je Teretana tenant.

---

## Arhitektura (Clean Architecture, 4 projekta)

| Projekat | Sadržaj | Reference |
|---|---|---|
| `Teretane.Domain` | Entiteti, `ITenantEntity` interfejs. Nema zavisnosti. | — |
| `Teretane.Application` | MediatR handleri (komande/query), DTO-vi, validacije, interfejsi repozitorijuma | Domain |
| `Teretane.Infrastructure` | EF Core `DbContext`, implementacije repozitorijuma, migracije, global query filter | Application, Domain |
| `Teretane.API` | Kontroleri, `Program.cs`, DI registracija, Swagger. Ulazna tačka. | Application, Infrastructure |

Obrasci: **MediatR** (CQRS handleri) + **repository pattern**.

Prosleđivanje `TeretanaId`: razmatrano kroz route parametar (`/api/teretane/{teretanaId}/clanovi`),
header (`X-Tenant-Id`) ili JWT. Route varijanta je najjednostavnija za demonstraciju.

---

## Model podataka (5 entiteta)

### Teretana (tenant — NE implementira `ITenantEntity`)
`Id`, `Naziv`, `Adresa`, `Grad`, `Email`

### Clan : ITenantEntity
`Id`, `TeretanaId`, `Ime`, `Prezime`, `Email`, `DatumRodjenja` (DateOnly), `DatumUclanjenja` (DateOnly)

### TipClanarine : ITenantEntity
`Id`, `TeretanaId`, `Naziv`, `Cena` (decimal), `TrajanjeDana` (int)

### Clanarina : ITenantEntity (spaja Clan + TipClanarine)
`Id`, `TeretanaId`, `ClanId`, `TipClanarineId`, `DatumPocetka` (DateOnly),
`DatumIsteka` (DateOnly), `Placena` (bool)

### Trening : ITenantEntity (log check-in-ova člana)
`Id`, `TeretanaId`, `ClanId`, `DatumVreme` (DateTime)

**Zašto Trening postoji:** log dolazaka člana, radi procene iskorišćenosti mesečne
članarine i mogućnosti ograničenja broja ulazaka. Namerno **bez** kolone `TipTreninga`
dok ne postoji logika koja bi je koristila.

### Veze (kardinalnost)
- Teretana 1—N Clan
- Teretana 1—N TipClanarine
- Clan 1—N Clanarina
- TipClanarine 1—N Clanarina
- Clan 1—N Trening

---

## Napomene za implementaciju

- **Cross-entity validacija:** u `Clanarina`, `TeretanaId` mora biti isti kao `TeretanaId`
  člana i tipa članarine na koje se odnosi. Global filter to ne hvata sam — ide u handler
  ili FluentValidation.
- Nullable reference tipovi su uključeni: `= string.Empty` na string propertijima,
  `= null!` na navigacionim propertijima (EF ih popunjava).
- `DateOnly` za datume bez vremena; `DateTime` za `Trening.DatumVreme` (vreme check-ina bitno).

---

## Dodatne informacije od profesorke

- Profesorka je potvrdila: zadržavamo Application sloj, CQRS i MediatR. Znači CLAUDE.md ostaje kako jeste po pitanju arhitekture — 4 sloja.

- Za tri repository razlike koje si uočio u odnosu na njen Vezbe11 kod:

- Lokacija interfejsa: zadrži IRepository i I*Repository interfejse u Teretane.Application (pošto Application sloj ostaje).
UnitOfWork oblik: prilagodi se njenom obrascu — IUnitOfWork kao kontejner koji drži repozitorijume kao property-je i jedini radi SaveChangesAsync, umesto da je svaki repository zaseban DI servis. Registruj samo IUnitOfWork u DI.
Sync vs async: zadrži async (GetAllAsync, dodaj CancellationToken). Ali koristi generički Find(Expression<Func<T,bool>>) stil umesto specifičnih metoda kao ExistsWithEmailAsync gde može.

## Status

- [x] Model odobren od profesorke
- [x] Solution + 4 projekta + reference
- [x] Domain sloj: `ITenantEntity` + 5 entiteta
- [x] Infrastructure: `DbContext` + global query filter za `TeretanaId`
- [x] Repository implementacije
- [x] MediatR handleri (CRUD po entitetu)
- [x] Kontroleri + Swagger

**SLEDEĆE →** ništa iz plana nije preostalo; testiraj kroz Postman i javi ako nešto zapne.
