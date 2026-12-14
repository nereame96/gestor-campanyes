# Gestor de Campanyes de Màrqueting

Aplicació full-stack desenvolupada amb **.NET 10** (ASP.NET Core Web API) i **Angular 22** per gestionar el cicle de vida i el consum de pressupost de campanyes de màrqueting.

---

## 1. Instruccions d'execució

### Requisits previs
* **.NET 10 SDK** (Visual Studio 2026 o CLI de .NET)
* **Node.js** (v20+) i **Angular CLI** (`@angular/cli`)

### 1.1. Executar el Backend (API .NET)
Des d'una terminal a l'arrel del repositori:
```bash
cd backend/Campaigns.Api
dotnet run
```
L'API quedarà escoltant per defecte a `https://localhost:7043` (i `http://localhost:5032`).
*(Opcionalment, es poden provar els 4 endpoints directament des de Visual Studio fent servir el fitxer `backend/Campaigns.Api/Campaigns.Api.http`).*

### 1.2. Executar els Tests Unitaris
Des de la carpeta `backend`:
```bash
cd backend
dotnet test
```
S'executaran els 9 tests unitaris en **xUnit** que validen les regles de negoci de l'entitat `Campaign` i la lògica del servei `CampaignService`.

### 1.3. Executar el Frontend (Angular)
En una segona terminal (mantenint el backend en execució):
```bash
cd frontend
npm install
ng serve
```
Obre el navegador a `http://localhost:4200`.

---

## 2. Decisions d'arquitectura i disseny

* **Estructura monolítica modular per carpetes:** He triat un únic projecte d'API (`Campaigns.Api`) organitzat per carpetes (`Entities`, `DTOs`, `Services`, `Controllers`, `Data`) més un projecte separat de tests (`Campaigns.Tests`). Com que l'abast del problema és petit, aquesta estructura evita la sobreenginyeria i manté el codi net i fàcil de navegar; si el projecte creixés, separaria el domini i la infraestructura en capes independents.
* **Encapsulament de les regles de negoci a l'entitat (`Campaign`):** He protegit les propietats de l'entitat amb `private set` i he centralitzat les transicions d'estat i validacions dins dels mètodes `Activate()`, `Pause()` i `Consume()`. D'aquesta manera, cap capa externa pot modificar l'estat o el pressupost saltant-se les regles del negoci, i a més facilita molt els tests unitaris directes sense dependències.
* **Gestió d'ambigüitats i límits:**
  * *Transicions d'estat:* No es permet passar directament d'`ESBORRANY` a `PAUSADA` (només es pot pausar una campanya que estigui `ACTIVA`). Una campanya `FINALITZADA` es considera immutable.
  * *Campanyes caducades:* Si s'arriba a esgotar el 100% del pressupost, la campanya passa automàticament a `FINALITZADA`. Si se supera la `dataFi`, el sistema bloqueja qualsevol nou consum o reactivació mantenint el seu estat històric.
  * *Validació d'imports i dates:* Es valida tant a nivel de DTO (`[Required]`, `[MinLength]`) com dins del domini (imports estrictament majors que 0, límits coherents de pressupost i comparació de dates normalitzades a **UTC**).
* **Persistència en memòria (`EF Core InMemory`):** He optat per Entity Framework Core amb base de dades en memòria per agilitzar l'execució i evitar generar fitxers `.db` o migracions innecessàries per a aquesta prova.
* **Mapatge explícit sense AutoMapper:** Com que només hi ha una entitat principal, he implementat un mètode estàtic `CampaignDTO.FromEntity()` per mantenir el mapatge explícit, sense dependències externes i fàcil de depurar.
* **Frontend reactiu i directe (Angular 22):** He utilitzat *Reactive Forms* (`FormGroup`) per a les validacions del formulari de creació i *Angular Signals* (`signal()`) per gestionar l'estat reactiu del llistat i els missatges d'error de la API.
* **Criteri en l'ús d'IA:** M'he recolzat en la meva experiència prèvia en projectes .NET per guiar la IA, descartant propostes massa complexes o sobreenginyerades i prioritzant sempre una arquitectura senzilla que entenc al 100%.

---

## 3. Millores futures (amb més temps o en producció)

* **Persistència relacional i rendiment:** Migrar d'EF Core InMemory a una base de dades relacional (PostgreSQL o SQL Server), afegint **índexs** als camps de consulta freqüent (com `Estat` i `DataFi`) per evitar escanejos complets de taula amb alts volums de dades.
* **Paginació:** Afegir paginació (`page` i `pageSize`) a l'endpoint `GET /campaigns` per evitar retornar milers de registres en una única resposta.
* **Control de concurrència optimista:** Afegir `[ConcurrencyCheck]` a la propietat `PressupostConsumit` (i gestionar l'excepció `DbUpdateConcurrencyException` retornant un `409 Conflict`) per garantir que dues peticions simultànies de consum no puguin superar mai el pressupost total.
* **Seguretat:** Implementar autenticació i autorització basada en **JWT** i rols d'usuari.
* **Tests d'integració i E2E:** Ampliar la bateria de proves amb `WebApplicationFactory` per testejar tot el pipeline HTTP de punta a punta i afegir tests de components al frontend.

---

## 4. Ús d'eines d'IA i Prompts utilitzats

Durant el desenvolupament he fet servir assistents d'IA com a suport per agilitzar l'estructura inicial, generar la base dels tests unitaris i contrastar decisions tècniques, revisant i adaptant sempre el codi generat al meu propi estil:

1. **Planificació inicial:**
   > *"Fes-me un petit esquema de com em recomanes començar aquesta prova."*
   *(Resultat: Vaig definir l'ordre de treball per blocs —domini, tests unitaris, persistència, API i Angular— i vaig decidir simplificar l'estructura proposada de 4 projectes a un únic projecte d'API amb carpetes).*

2. **Disseny de l'entitat de domini:**
   > *"Vull crear l'entitat `Campaign` en C# dins de `Campaigns.Api.Entities` fent servir el meu enum `CampaignStatus` (`ESBORRANY`, `ACTIVA`, `PAUSADA`, `FINALITZADA`), amb `private set` a les propietats, constructor privat per a EF Core, constructor públic amb validacions de creació i els mètodes `Activate`, `Pause` i `Consume`."*
   *(Resultat: Vaig obtenir l'estructura base de l'entitat encapsulada i vaig ajustar el maneig de dates a UTC).*

3. **Generació de tests unitaris:**
   > *"Siusplau, crea'm 3 tests unitaris bàsics en xUnit per a l'entitat `Campaign` cobrint els casos més importants: creació vàlida, error en crear amb pressupost invàlid o dates incorrectes, i consum de pressupost fins que passa automàticament a `FINALITZADA`."*
   *(Resultat: Em va servir de base per crear `CampaignTests.cs` i posteriorment ampliar-ho amb els tests de `CampaignServiceTests.cs`).*

4. **Elecció i simplificació de la persistència:**
   > *"Per guardar les dades d'aquesta API, què em recomanes més per a aquesta prova: `EF Core InMemory` o `SQLite`? Vull una opció senzilla sense haver de gestionar fitxers ni migracions."*
   > *"Crec que l'`AppDbContext` proposat és massa complex per a aquesta prova. Prefereixo una versió més senzilla i estàndard que entengui bé i que sigui fàcil de mantenir."*
   *(Resultat: Vaig configurar `EF Core InMemory` amb un `AppDbContext` net i clàssic, deixant el control de concurrència documentat a l'apartat de millores futures).*

5. **Interfície d'usuari en Angular:**
   > *"Ajuda'm a crear una vista senzilla en Angular per llistar, filtrar per estat, crear campanyes i executar les accions d'activar, pausar i consumir pressupost."*
   *(Resultat: Vaig adaptar la proposta inicial per fer servir `FormGroup` (Reactive Forms), etiquetes accessibles i `signal()` d'Angular 22).*
