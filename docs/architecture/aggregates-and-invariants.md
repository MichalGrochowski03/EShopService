# Lab 2 – Obiekty wartości i silnie typowane identyfikatory

## 1. Zakres modelu

Model dotyczy procesu zakupu w sklepie internetowym przedstawionego na tablicy Event Storming z Lab 1. Obejmuje trzy Bounded Contexts: **Sprzedaż**, **Płatność** oraz **Magazyn i realizacja**. Wyróżniono cztery agregaty: `Order` (Zamówienie), `Payment` (Płatność), `StockItem` (Pozycja magazynowa) i `Fulfillment` (Realizacja zamówienia).

Koszyk jest traktowany jako zamówienie w stanie roboczym (`Draft`), zgodnie z przyjętym na tablicy podziałem agregatów. Nie wydzielamy odrębnego agregatu koszyka ani nie rozszerzamy zakresu o fakturowanie.

## 2. Katalog Value Objects

Obiekty wartości porównuje się na podstawie wszystkich ich składowych, a nie odrębnej tożsamości. Są niemutowalne: operacje domenowe zwracają nowe, zwalidowane instancje. Nieudana walidacja powoduje odrzucenie tworzonej wartości (również wartości będącej wynikiem operacji), bez zmiany obiektu źródłowego.

| Value Object | Atrybuty i typy (C#) | Reguły samowalidacji – odrzucane wartości | Operacja domenowa zwracająca nową instancję |
| --- | --- | --- | --- |
| `Money` | `Amount: decimal`, `Currency: string` | Kwota ujemna, kwota wymagająca zaokrąglenia do dwóch miejsc po przecinku, waluta inna niż `PLN` (w tym `null` i pusty napis). Zero jest dozwolone. | `Add(Money other)` – zwraca sumę obu kwot w PLN; np. 20,00 + 5,00 = 25,00 PLN. Wynik poza zakresem `decimal` jest odrzucany. |
| `Quantity` | `Value: int` | Wartość mniejsza niż 1; wynik operacji większy niż `int.MaxValue`. Zero nie jest poprawną ilością zamawianego produktu. | `IncreaseBy(Quantity additional)` – zwraca nową ilość, np. 2 + 3 = 5 sztuk. |
| `DeliveryOption` | `Method: DeliveryMethod` (enum: `Courier`, `PickupPoint`), `Fee: Money` | Metoda niebędąca jednym z dwóch obsługiwanych wariantów (również nieznana wartość enum); brak opłaty (`null`) lub niepoprawna wartość `Money`. Dostawa bezpłatna jest reprezentowana przez 0 PLN. | `ChangeFee(Money newFee)` – tworzy opcję z tą samą metodą i nową opłatą, np. `Courier` 15 PLN → `Courier` 10 PLN. |
| `OrderLine` | `ProductId: ProductId`, `Quantity: Quantity`, `UnitPrice: Money` | Pusty identyfikator produktu (`Guid.Empty`), brak lub niepoprawna ilość albo cena, iloczyn ceny i ilości wykraczający poza zakres `decimal`. | `IncreaseQuantity(Quantity additional)` – zwraca nową pozycję tego samego produktu z większą ilością i niezmienioną ceną jednostkową. |

`OrderLine` nie ma własnego identyfikatora: reprezentuje pozycję produktu w konkretnym zamówieniu jako wartość. Zmiana ilości oznacza zastąpienie pozycji nową wartością w agregacie `Order`.

### Zastosowanie w modelu

- `Money` – ceny produktów, koszt dostawy, wartość zamówienia i kwota płatności.
- `Quantity` – ilość zamawiana i rezerwowana; nie służy do reprezentowania zerowego stanu magazynowego.
- `DeliveryOption` – wynik komendy „Wybierz sposób dostawy”.
- `OrderLine` – zawartość koszyka/zamówienia; wykorzystywana przez komendę „Dodaj produkt do koszyka”.

Wartość zamówienia to suma iloczynów ilości i cen jednostkowych wszystkich pozycji oraz koszt wybranej dostawy. `Order` utrwala tę wartość przy złożeniu zamówienia; po złożeniu pozycje i dostawa nie podlegają edycji.

## 3. Silnie typowane identyfikatory

| Identyfikator | Typ bazowy | Identyfikowana encja / agregat |
| --- | --- | --- |
| `CustomerId` | `Guid` | Klient – identyfikator składającego zamówienie |
| `ProductId` | `Guid` | Produkt – referencja w pozycji zamówienia i magazynie |
| `OrderId` | `Guid` | Zamówienie (`Order`) |
| `PaymentId` | `Guid` | Płatność (`Payment`) |
| `StockItemId` | `Guid` | Pozycja magazynowa (`StockItem`) |
| `FulfillmentId` | `Guid` | Realizacja zamówienia (`Fulfillment`) |

Każdy identyfikator stanowi osobny niemutowalny typ, przechowujący `Guid` różny od `Guid.Empty`. Nie stosujemy niejawnych konwersji do `Guid` ani między typami identyfikatorów. Przykładowa sygnatura `MarkOrderAsPaid(OrderId orderId, PaymentId paymentId)` wykryje na etapie kompilacji przypadkowe zamienienie identyfikatorów miejscami.

Identyfikatory są odrębne od czterech wymaganych Value Objects i nie są zaliczane do ich liczby. Odwołania do Klienta i Produktu nie oznaczają dodania nowych agregatów do modelowanego procesu.

## 4. Założenia projektowe

- Sklep w tej wersji obsługuje wyłącznie PLN, kwoty z dokładnością do grosza oraz dwie przykładowe metody dostawy: kurier i punkt odbioru.
- Ceny jednostkowe oraz koszt dostawy zostają utrwalone w zamówieniu w momencie złożenia.
- Reguły te doprecyzowują szczegóły niewidoczne na tablicy Event Storming; nie zmieniają przebiegu procesu z Lab 1.
