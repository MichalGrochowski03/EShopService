# Lab 2 – Maszyna stanów zamówienia, niezmienniki i wzorzec projektowy

## 1. Główny agregat

Głównym agregatem jest `Order` (Zamówienie) w kontekście **Sprzedaż**. Obejmuje koszyk rozumiany jako zamówienie robocze, złożenie zamówienia, decyzję wynikającą z rezerwacji produktów oraz oznaczenie zamówienia jako opłaconego lub anulowanego.

Płatność i rezerwacja są obsługiwane przez odrębne agregaty. `Order` korzysta z potwierdzonych wyników ich operacji przekazywanych przez polityki. Nie wywołuje bezpośrednio operacji operatora płatności ani magazynu.

## 2. Maszyna stanów agregatu Order

```mermaid
stateDiagram-v2
    state "Robocze (Draft)" as Draft
    state "Złożone (Submitted)" as Submitted
    state "Zatwierdzone (Approved)" as Approved
    state "Opłacone (Paid)" as Paid
    state "Odrzucone (Rejected)" as Rejected
    state "Anulowane (Cancelled)" as Cancelled

    [*] --> Draft : Utworzenie zamówienia roboczego
    Draft --> Draft : AddProduct [poprawna pozycja]
    Draft --> Draft : SelectDelivery [poprawna opcja]
    Draft --> Submitted : SubmitOrder [co najmniej jedna pozycja i wybrana dostawa]
    Submitted --> Approved : ApproveOrder [pełna rezerwacja potwierdzona]
    Submitted --> Rejected : RejectOrder [rezerwacja odrzucona]
    Approved --> Paid : MarkOrderAsPaid [zaakceptowana płatność zgodna z zamówieniem i kwotą]
    Approved --> Cancelled : CancelOrder [płatność odrzucona dla tego zamówienia]

    Paid --> [*]
    Rejected --> [*]
    Cancelled --> [*]

    note right of Submitted
        Zakazane: AddProduct, SelectDelivery.
        Zamówienie nie podlega już edycji.
    end note
    note right of Paid
        Zakazane: CancelOrder, MarkOrderAsPaid.
        Brak ponownego opłacenia lub anulowania.
    end note
```

Stan `Paid` kończy cykl życia agregatu w modelu kontekstu Sprzedaż. Dalszy proces z Lab 1 (rozliczenie rezerwacji, przekazanie do realizacji, kompletowanie, pakowanie, wysyłka, doręczenie i zakończenie realizacji) odbywa się w kontekście **Magazyn i realizacja**, w agregatach `StockItem` oraz `Fulfillment`. Nie dodajemy tych stanów do agregatu `Order`.

Utworzenie roboczego zamówienia reprezentuje technicznie inicjalizację agregatu przed dodaniem pierwszego produktu, a nie dodatkowe wymagane zdarzenie biznesowe. Polityka anulowania zamówień reaguje na odrzucenie płatności, ale operacja anulowania należy do kontekstu Sprzedaż.

## 3. Katalog niezmienników biznesowych

Poniższe reguły dotyczą zachowania agregatu i dopuszczalnych zmian jego stanu, nie jedynie walidacji typów danych. Naruszenie reguły powoduje rzucenie wskazanego wyjątku domenowego. Operacja jest odrzucana bez zmiany stanu i bez emitowania zdarzenia sukcesu.

| ID | Agregat | Niezmiennik biznesowy | Wyjątek domenowy |
| --- | --- | --- | --- |
| INV-01 | `Order` | Pozycje i sposób dostawy można zmieniać tylko w stanie `Draft`. Po złożeniu zamówienia jego zawartość i koszt są niezmienne. | `OrderModificationNotAllowedException` |
| INV-02 | `Order` | Przejście do `Submitted` jest możliwe tylko ze stanu `Draft`, gdy zamówienie zawiera co najmniej jedną pozycję i wybraną opcję dostawy. W momencie złożenia utrwala się pełną wartość zamówienia (produkty + dostawa). | `OrderSubmissionNotAllowedException` |
| INV-03 | `Order` | Zatwierdzenie lub odrzucenie jest możliwe tylko ze stanu `Submitted`. Zatwierdzenie wymaga potwierdzenia pełnej rezerwacji ilości każdego produktu dla tego `OrderId`; odrzucenie wymaga potwierdzonego odrzucenia rezerwacji dla tego `OrderId`. | `OrderDecisionNotAllowedException` |
| INV-04 | `Order` | Oznaczenie zamówienia jako opłaconego jest możliwe wyłącznie ze stanu `Approved`, po otrzymaniu potwierdzonej zaakceptowanej płatności dla tego zamówienia, której kwota i waluta są dokładnie zgodne z utrwaloną wartością zamówienia. Ponowne oznaczenie jako opłacone jest niedozwolone. | `OrderPaymentNotAllowedException` |
| INV-05 | `Order` | Anulowanie jest możliwe wyłącznie ze stanu `Approved`, po potwierdzonym odrzuceniu płatności dotyczącej tego zamówienia. Nie wolno anulować zamówienia już opłaconego, odrzuconego lub anulowanego. | `OrderCancellationNotAllowedException` |

Rezultaty rezerwacji i płatności są przekazywane w komunikatach z właściwych kontekstów i powiązane z `OrderId` (oraz odpowiednim `PaymentId` w przypadku płatności). Agregat sprawdza te informacje przed zmianą własnego stanu, bez sięgania do wnętrza innych agregatów.

## 4. Scenariusze Given–When–Then (TDD)

### Scenariusz 1 – pozytywny: złożenie zamówienia (INV-02)

- **Given:** Zamówienie jest w stanie `Draft`, zawiera 2 sztuki produktu po 40 PLN i wybraną dostawę kurierską za 20 PLN.
- **When:** Wykonywana jest komenda `SubmitOrder`.
- **Then:** Stan zmienia się na `Submitted`, utrwalona wartość wynosi 100 PLN, a agregat emituje zdarzenie `OrderSubmitted` („Złożono zamówienie”).

### Scenariusz 2 – pozytywny: oznaczenie zamówienia jako opłaconego (INV-04)

- **Given:** Zamówienie jest w stanie `Approved`, ma utrwaloną wartość 100 PLN, a operator potwierdził zaakceptowaną płatność 100 PLN dla tego samego zamówienia.
- **When:** Polityka akceptowania zamówień inicjuje komendę `MarkOrderAsPaid` z potwierdzonym wynikiem płatności.
- **Then:** Stan zmienia się na `Paid`, a agregat emituje zdarzenie `OrderPaid` („Zamówienie zostało opłacone”).

### Scenariusz 3 – negatywny: próba złożenia pustego koszyka (INV-02)

- **Given:** Zamówienie jest w stanie `Draft`, ma wybraną opcję dostawy, ale nie zawiera żadnej pozycji.
- **When:** Wykonywana jest komenda `SubmitOrder`.
- **Then:** Zostaje rzucony `OrderSubmissionNotAllowedException`. Stan pozostaje `Draft`, a zdarzenie `OrderSubmitted` nie zostaje wyemitowane.

### Scenariusz 4 – negatywny: próba anulowania opłaconego zamówienia (INV-05)

- **Given:** Zamówienie jest w stanie `Paid`. Po czasie dociera komunikat o odrzuceniu innej próby płatności dla tego zamówienia.
- **When:** Polityka próbuje wykonać komendę `CancelOrder`.
- **Then:** Zostaje rzucony `OrderCancellationNotAllowedException`. Stan pozostaje `Paid`, a zdarzenie `OrderCancelled` nie zostaje wyemitowane.

## 5. Wzorzec projektowy – Strategy

**Zastosowanie:** wyznaczanie kosztu dostawy w kontekście Sprzedaż podczas komendy „Wybierz sposób dostawy” (`SelectDelivery`).

Algorytm wyliczenia kosztu dostawy jest wydzielony z agregatu do wymiennej strategii `IShippingCostStrategy`. Każda obsługiwana metoda dostawy ma własną implementację strategii. Dzięki temu zmiana cennika lub dodanie metody dostawy nie wymaga modyfikowania logiki cyklu życia `Order`.

Przykładowy kontrakt C#:

```csharp
public interface IShippingCostStrategy
{
    DeliveryMethod Method { get; }
    Money CalculateCost();
}
```

Przykładowe implementacje: `CourierShippingCostStrategy` (20 PLN) i `PickupPointShippingCostStrategy` (10 PLN). Kwoty są przykładowymi stawkami przyjętymi na potrzeby modelu. Kod aplikacyjny wybiera strategię zgodną z wybraną metodą, wylicza koszt i przekazuje `DeliveryOption` do operacji `SelectDelivery` agregatu `Order`. Agregat kontroluje poprawność stanu i utrwala koszt w chwili złożenia zamówienia. Strategia nie jest dodatkowym agregatem ani osobną fazą procesu.

## 6. Założenia i otwarte kwestie

- Przyjęto, że odrzucenie płatności prowadzi do anulowania nieopłaconego zamówienia, zgodnie ze ścieżką na diagramie Lab 1.
- Koszyk jest zamówieniem w stanie `Draft`. Nie wprowadzamy dodatkowego agregatu koszyka.
- Dwa Hot Spoty z Lab 1 (jednoczesna rezerwacja ostatniej sztuki i zwolnienie rezerwacji po anulowaniu) pozostają pytaniami do doprecyzowania w kontekście Magazyn i realizacja. Nie rozszerzamy o ich rozwiązania maszyny stanów `Order`.
