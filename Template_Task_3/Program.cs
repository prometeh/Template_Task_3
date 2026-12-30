using Template_Task_3.DemoClasses;
using Template_Task_3.Helpers;
using Template_Task_3.StackAndHeap;

namespace Template_Task_3;

internal class Program
{
    // Dictionary: snabb uppslagning av produkter via produktkod (key = kod, value = produkt)
    static Dictionary<string, Product> products = new Dictionary<string, Product>();

    // List: enkel logg över vad som hänt i programmet — ordnad och växer dynamiskt
    static List<string> logMessages = new List<string>();

    // Queue: FIFO — kunder betjänas i den ordning de ställde sig i kön
    static Queue<Customer> customerQueue = new Queue<Customer>();

    // Stack: LIFO — används för att kunna ångra den senaste försäljningen
    static Stack<Sale> saleHistory = new Stack<Sale>();

    static string ReadLine => Console.ReadLine() ?? string.Empty;

    static void Main(string[] args)
    {
        SeedProducts();

        bool running = true;

        do
        {
            PrintMenu();

            Console.Write("Välj: ");
            string choice = ReadLine;

            Console.WriteLine();

            switch (choice)
            {
                case MenuConstants.ShowProducts:
                    PrintProducts();
                    break;

                case MenuConstants.FindProduct:
                    FindProduct();
                    break;

                case MenuConstants.AddProduct:
                    AddProduct();
                    break;

                case MenuConstants.ChangeStock:
                    ChangeStock();
                    break;

                case MenuConstants.GetBetterPrice:
                    Console.Write("Ange produktkod: ");
                    GetPriceBetter(ReadLine.ToUpper());
                    break;

                case MenuConstants.AddCustomerToQueue:
                    AddCustomerToQueue();
                    break;

                case MenuConstants.ServeNextCustomer:
                    ServeNextCustomer();
                    break;

                case MenuConstants.PrintCustomerQueue:
                    PrintCustomerQueue();
                    break;

                case MenuConstants.SellProduct:
                    SellProduct();
                    break;

                case MenuConstants.UndoLastSale:
                    UndoLastSale();
                    break;

                case MenuConstants.PrintLog:
                    PrintLog();
                    break;

                case MenuConstants.ArrayLab:
                    ArrayLab();
                    break;

                case MenuConstants.ListLab:
                    ListLab();
                    break;

                case MenuConstants.ReverseTextLab:
                    ReverseTextLab();
                    break;

                case MenuConstants.WordCountLab:
                    WordCountLab();
                    break;

                case MenuConstants.ParenthesesLab:
                    ParenthesesLab();
                    break;

                case MenuConstants.MemoryLab:
                    MemoryLab();
                    break;

                case MenuConstants.RecursionLab:
                    RecursionLab();
                    break;

                case MenuConstants.SaveLogToFile:
                    SaveLogToFile();
                    break;

                case MenuConstants.Exit:
                    running = false;
                    break;

                default:
                    Console.WriteLine("Felaktigt val.");
                    break;
            }

            Console.WriteLine();
            Console.WriteLine("Tryck på valfri tangent för att fortsätta...");
            Console.ReadKey();
            Console.Clear();
        } while (running);
    }

    static void PrintMenu()
    {
        Console.WriteLine(MenuConstants.Title);
        Console.WriteLine();

        foreach (MenuItem item in MenuConstants.Items)
        {
            Console.WriteLine(item);
        }

        Console.WriteLine();
    }

    #region Dictionary

    // ============================================================
    // DEL 1 - PRODUKTER OCH DICTIONARY
    // ============================================================

    static void SeedProducts()
    {
        // Exempel på hur du lägger till en produkt i dictionaryn:
        // products["KAFFE"] = new Product("KAFFE", "Kaffe", 15.00m, 50);
        //
        // Lägg till minst 10 produkter i products-dictionaryn.
        // Välj egna koder, namn, priser och lagersaldon.

        products["VÄRMEMATTA"] = new Product(
            "VÄRMEMATTA",
            "Reptil Värmematta med termostat",
            379.00m,
            23
        );
        products["UVB-BELYSNING-A"] = new Product(
            "UVB-BELYSNING-A",
            "UVB Belysning 6% 60cm",
            1399.00m,
            7
        );
        products["UVB-BELYSNING-B"] = new Product(
            "UVB-BELYSNING-B",
            "UVB Belysning 2.5% 90cm",
            1499.00m,
            13
        );
        products["EXO-TERRA-XL"] = new Product(
            "EXO-TERRA-XL",
            "Reptil Terrarium Extra Large",
            5695.00m,
            2
        );
        products["EXO-TERRA-L"] = new Product("EXO-TERRA-L", "Reptil Terrarium Large", 3399.00m, 5);
        products["EXO-TERRA-M"] = new Product(
            "EXO-TERRA-M",
            "Reptil Terrarium Medium",
            2279.00m,
            11
        );
        products["EXO-TERRA-S"] = new Product(
            "EXO-TERRA-S",
            "Reptil Terrarium Small",
            1479.00m,
            17
        );
        products["FODER-A"] = new Product("FODER-A", "Reptil Foder Möss - Pinky 100st", 300.00m, 5);
        products["FODER-B"] = new Product(
            "FODER-B",
            "Reptil Foder Möss - Specky 100st",
            379.00m,
            3
        );
        products["FODER-C"] = new Product("FODER-C", "Reptil Foder Möss - Fuzzy 100st", 379.00m, 2);
    }

    static void PrintProducts()
    {
        Console.WriteLine("=== Produkter ===");

        // Loopa igenom dictionaryn products.
        // Skriv ut varje produkt.
        // Räkna även ut totalt lagervärde.
        // Lagervärde för en produkt:
        // product.Price * product.Stock
        decimal totaltVärde = 0;
        int itemNo = 1;
        foreach (var p in products)
        {
            Console.WriteLine(
                $"{itemNo}. {p.Value.Name} ({p.Value.Code}), Pris: {p.Value.Price} SEK, Lagerstatus: {p.Value.Stock} St. "
            );
            itemNo++;
            totaltVärde += p.Value.Price * p.Value.Stock;
        }

        Console.WriteLine(Environment.NewLine);
        Console.WriteLine("=== Ekonomistatus ===");
        Console.WriteLine($"Totalt lagervärde: {totaltVärde} SEK");

        // Fråga:
        Console.WriteLine(Environment.NewLine);
        Console.WriteLine("=== Fråga: Varför passar Dictionary bra för ett produktregister? ===");

        Console.WriteLine(
            "Svar: För att i C#, med key, value i Dictionary, vi kan lagra produktinformation på ett kortfattat och isolerat sätt med en unik key som fungerar som ett id."
        );
    }

    static Product? FindProduct(bool printQnA = true)
    {
        Console.Write("Ange produktkod: ");

        // Hämta produktens code
        // Gör koden till stora bokstäver med .ToUpper()
        // Slå upp produkten med TryGetValue
        // Om produkten finns, skriv ut den.
        // Om produkten saknas, skriv ett felmeddelande.
        string input = InputHelpers.ReadString("").ToUpper();
        string result = products.TryGetValue(input, out Product? product)
            ? product.ToString()
            : "Produkten hittades inte!";

        Console.WriteLine(result);

        // Fråga:
        if (printQnA)
        {
            Console.WriteLine(Environment.NewLine);
            Console.WriteLine(
                "=== Fråga: Varför är TryGetValue bättre än att skriva products[code] direkt? ==="
            );

            Console.WriteLine(
                "Svar: För att detta är mer idiomatiskt och läsbart, att använda products[code] man behöver att hanteras för KeyNotFoundException. Men TryGetValue ordna detta för oss."
            );
        }

        return product;
    }

    static void AddProduct()
    {
        // Läs in produktkod.
        // Gör produktkoden till stora bokstäver med .ToUpper().
        // Kontrollera om koden redan finns i products — skriv felmeddelande om den gör det.
        // Läs in namn.
        // Läs in pris (använd InputHelpers.ReadDecimal).
        // Läs in lagersaldo (använd InputHelpers.ReadInt).
        // Skapa ett Product-objekt.
        // Lägg till produkten i products-dictionaryn.
        // Lägg till ett loggmeddelande i logMessages.
        string key = InputHelpers.ReadString("infoga produktkod: ").ToUpper();
        bool isFound = products.ContainsKey(key);

        if (isFound)
        {
            Console.WriteLine(
                "Det finns en produkt med samma produktkod, försök igen med en ny kod!"
            );
        }
        else
        {
            string name = InputHelpers.ReadString("Produktens namn: ");
            decimal price = InputHelpers.ReadDecimal("Produktens pris: ");
            int inventoryBalance = InputHelpers.ReadInt("Produktens lagersaldo: ");
            Product newItem = new Product(key, name, price, inventoryBalance);
            string logMsg = products.TryAdd(key, newItem)
                ? $"{newItem.ToString()} har lagts till i products"
                : $"{newItem.ToString()} har INTE lagts till i products";
            logMessages.Add(logMsg);
        }

        // Fråga:
        // Vad är nyckeln och vad är värdet i products?
        Console.WriteLine(Environment.NewLine);
        Console.WriteLine("=== Fråga: Vad är nyckeln och vad är värdet i products? ===");

        Console.WriteLine(
            "Svar: nyckeln är ett unik produktkod som är typ av string, och värdet är produkten som är typ av Product."
        );
    }

    static void ChangeStock()
    {
        // Läs in produktkod.
        // Slå upp produkten med TryGetValue.
        // Läs in nytt lagersaldo från användaren.
        // Validera
        // Ändra produktens Stock. Validera även i product
        //
        // Logga ändringen.
        Product? product = FindProduct(printQnA: false);
        string logMsg = "Misslyckades försök att ändra lagersaldo för en ogiltig produkt.";

        if (product is not null)
        {
            int inventoyBalance = product.Stock;
            Console.WriteLine($"Nuvarande lagersaldo: {inventoyBalance}");
            int newInventoryBalance = InputHelpers.ReadInt("Ny lagersaldo: ");
            if (newInventoryBalance >= 0)
            {
                Console.WriteLine($"Innan förändring: {product.ToString()}");
                product.Stock = newInventoryBalance;
                Console.WriteLine($"Efter förändring: {product.ToString()}");

                logMsg =
                    $"Lagersaldo för {product.Name} har ändrats från {inventoyBalance} till {newInventoryBalance}";
            }
            else
            {
                Console.WriteLine(
                    "Det går inte att ändra lagersaldo till negativt värde, försök igen!"
                );
                logMsg = "Misslyckades försök att ändra lagersaldo till negativt värde.";
            }
        }

        logMessages.Add(logMsg);
    }

    static decimal GetPriceBad(string code)
    {
        if (code == "KAF")
        {
            return 15;
        }
        else if (code == "TE")
        {
            return 12;
        }
        else if (code == "BUL")
        {
            return 18;
        }
        else if (code == "MCK")
        {
            return 35;
        }
        else
        {
            return -1;
        }
    }

    static decimal GetPriceBetter(string code)
    {
        // Skriv om GetPriceBad med en lokal Dictionary istället för if/else.
        // Samma fyra produkter och priser som i GetPriceBad ska finnas.
        // Använd TryGetValue för att slå upp priset.
        // Returnera priset om koden finns, annars -1.
        //
        // Jämför sedan de två metoderna — vad händer om du behöver lägga till
        // en femte produkt? Vilken metod är enklare att utöka?
        Dictionary<string, decimal> productsCodeWithPrices = new Dictionary<string, decimal>();
        productsCodeWithPrices.Add("KAF", 15);
        productsCodeWithPrices.Add("TE", 12);
        productsCodeWithPrices.Add("BUL", 18);
        productsCodeWithPrices.Add("MCK", 35);

        decimal price = productsCodeWithPrices.TryGetValue(code, out decimal value) ? value : -1;

        string msg =
            price >= 0 ? $"Priset för {code}: {price} SEK" : "Inga produkt hittades, försök igen.";

        Console.WriteLine(msg);

        // Fråga:
        Console.WriteLine(Environment.NewLine);
        Console.WriteLine(
            "=== Fråga: Varför är Dictionary-lösningen bättre än många if/else-satser? ==="
        );

        Console.WriteLine(
            "Svar: Utöver läsbarhet är det lättare att underhålla och utöka. Det är också mer robust på grund av dictionaryn datastruktur."
        );

        return price;
    }

    #endregion

    #region Queue

    // ============================================================
    // DEL 2 - QUEUE
    // ============================================================

    static void AddCustomerToQueue()
    {
        // Läs in kundens namn (använd InputHelpers.ReadString).
        // Skapa ett Customer-objekt med namnet.
        // Lägg kunden i customerQueue med Enqueue.
        // Skriv ut att kunden lagts till och vilken plats i kön de har.
        // Lägg till ett loggmeddelande i logMessages.
        string name = InputHelpers.ReadString("Kundens namn: ");
        Customer customer = new Customer(name);
        customerQueue.Enqueue(customer);
        Console.WriteLine(
            $"Kunden with namn: {customer.Name} har lagt till kön.\n Kunden plats i kön: {customerQueue.Count()}."
        );
        logMessages.Add(
            $"Kund med namnet {customer.Name} har placerats i kön @ {customer.AddedAt.ToString("yyyy-MM-dd HH:mm:ss")}"
        );

        // Fråga:
        Console.WriteLine(Environment.NewLine);
        Console.WriteLine("=== Fråga: Vad betyder FIFO? ===");

        Console.WriteLine(
            "Svar: First In First Out, det betyder att när vi ta bort ett element från kön, det är första/äldst elementet."
        );
    }

    static void ServeNextCustomer()
    {
        // Kontrollera om customerQueue är tom — skriv meddelande om den är det.
        // Om den inte är tom:
        // Använd Dequeue för att ta bort och hämta den första kunden.
        // Skriv ut vilken kund som blev betjänad.
        // Lägg till ett loggmeddelande i logMessages.
        string msg = "Det finns inga kunder i kö!";

        if (customerQueue.Any())
        {
            Customer customer = customerQueue.Dequeue();
            msg = $"Kunden med namnet {customer.Name} har blivit betjänad.";
        }

        Console.WriteLine(msg);
        logMessages.Add(msg);

        // Fråga:
        Console.WriteLine(Environment.NewLine);
        Console.WriteLine("=== Fråga: Varför passar Queue bättre än Stack för en kundkö? ===");
        Console.WriteLine(
            "Svar: För att vi vill behålla våras FIFO metod av Queue eftersom den representerar äkta modellen i verkligheten för kundkö."
        );
    }

    static void PrintCustomerQueue()
    {
        Console.WriteLine("=== Kundkö ===");

        // Om customerQueue är tom, skriv att kön är tom.
        // Annars: loopa igenom customerQueue med en räknare.
        // Skriv ut platsnummer, namn och tidsstämpel för varje kund.
        //
        // Exempel:
        // 1. Kalle (2026-05-26 10:01)
        // 2. Greta (2026-05-26 10:02)
        // 3. Stina (2026-05-26 10:03)
        //
        // Tips: foreach fungerar på Queue utan att ta bort elementen.
        if (customerQueue.Any())
        {
            int num = 1;
            foreach (Customer customer in customerQueue)
            {
                Console.WriteLine(
                    $"{num}. {customer.Name} ({customer.AddedAt.ToString("yyyy-MM-dd HH:mm")})"
                );
                num++;
            }
        }
        else
        {
            Console.WriteLine("Kön är tom.");
        }
    }

    #endregion

    #region Stack

    // ============================================================
    // DEL 3 - STACK OCH FÖRSÄLJNING
    // ============================================================

    static void SellProduct()
    {
        // Kontrollera om customerQueue är tom — skriv meddelande om den är det.
        // Använd Peek för att se vilken kund som står först (utan att ta bort dem).
        // Läs in produktkod.
        // Slå upp produkten med TryGetValue.
        // Kontrollera att produkten finns i lager (Stock > 0).
        // Minska produktens Stock med 1.
        // Skapa ett Sale-objekt med produktinfo och kundens namn.
        // Lägg Sale-objektet på saleHistory med Push.
        // Lägg till ett loggmeddelande i logMessages.
        //
        // Extra:
        // Bestäm om kunden ska tas bort från kön efter köp eller inte.
        // Motivera ditt val i kommentar.
        // Jag bestämde att kunden ska tas bort från kön efter köp så att vi kan fortsätta med
        // andra kunder i kön helt enkelt.

        if (customerQueue.Any())
        {
            Customer customer = customerQueue.Peek();
            bool buyMore = false;
            do
            {
                Product? product = FindProduct(printQnA: false);
                string msg =
                    $"Misslyckades försök att beställa en produkt av {customer.Name} - Orsak: ";

                if (product != null)
                {
                    if (product.Stock > 0)
                    {
                        --product.Stock;
                        Sale order = new Sale(
                            product.Code,
                            product.Name,
                            product.Price,
                            customer.Name
                        );

                        saleHistory.Push(order);
                        msg = $"{order.ToString()}";
                        Console.WriteLine("Beställning lyckades.");
                    }
                    else
                    {
                        Console.WriteLine("Slut i lager, kom tillbaka senare.");
                        msg = $"{msg} brist på produkt: {product.ToString()}";
                    }
                }
                else
                {
                    msg = $"{msg} oidentifierad produktkod";
                }
                logMessages.Add(msg);
                ASK_AGAIN:
                string input = InputHelpers.ReadString("Vill du beställa mer? (y/N)").ToLower();
                switch (input)
                {
                    case "y" or "yes" or "j" or "ja":
                        buyMore = true;
                        break;
                    case "n" or "no" or "nej":
                        buyMore = false;
                        break;
                    default:
                        Console.WriteLine("Svara med ja/j/yes/y eller nej/n/no!");
                        goto ASK_AGAIN;
                }
            } while (buyMore);
            Customer satisfiedCustomer = customerQueue.Dequeue();
            string dequeueMsg = $"Kunden {satisfiedCustomer.Name} har lämnat kön.";
            Console.WriteLine(dequeueMsg);
            logMessages.Add(dequeueMsg);
        }
        else
        {
            Console.WriteLine("Det finns ingen kund i kön!");
            logMessages.Add(
                "Misslyckades försök att sälja en produkt - Orsak: Det finns ingen kund i kön!"
            );
        }

        // Fråga:
        Console.WriteLine(Environment.NewLine);
        Console.WriteLine("=== Fråga: Varför sparar vi försäljningar i en Stack? ===");
        Console.WriteLine(
            "Svar: För att vi vill behålla stackens LIFO metoden, eftersom den representerar äkta modellen i verkligheten för tidbaserad (saleHistory) data när vi behöver att gå från sist till tillbaka."
        );
    }

    static void UndoLastSale()
    {
        // Kontrollera om saleHistory är tom — skriv meddelande om den är det.
        // Om den inte är tom:
        // Använd Pop för att hämta och ta bort senaste försäljningen.
        // Slå upp produkten i products med försäljningens ProductCode.
        // Öka produktens Stock med 1.
        // Logga vad som ångrades i logMessages.

        if (saleHistory.Any())
        {
            Sale latestSale = saleHistory.Pop();
            Product returnedProduct = products[latestSale.ProductCode];
            ++returnedProduct.Stock;
            logMessages.Add(
                $"Kund: {latestSale.CustomerName} har returnerat produkten: {returnedProduct.ToString()}."
            );
        }
        else
        {
            Console.WriteLine("Det finns ingen beställning history i systemet.");
        }

        // Fråga:
        Console.WriteLine(Environment.NewLine);
        Console.WriteLine("=== Fråga: Vad betyder LIFO? ===");
        Console.WriteLine(
            "Svar: Last In First Out, det betyder att när vi ta bort ett element från kön, det är sista/nyaste elementet."
        );
    }

    static void ReverseTextLab()
    {
        Console.WriteLine("=== Stack-labb: vänd text ===");

        // Läs in en text från användaren.
        // Skriv ut texten bakofram använd en lämplig collektion.
        string input = InputHelpers.ReadString(
            "jag kommer att skriva ut vad du skriver bakofram: "
        );

        // googlade detta, man kan även använda Array.Reverse(str.toCharArray())
        Console.WriteLine($"Bakfram: {new String(input.Reverse().ToArray())}");
    }

    #endregion

    #region List

    // ============================================================
    // DEL 4 - LIST
    // ============================================================

    static void PrintLog()
    {
        Console.WriteLine("=== Logg ===");

        // Om logMessages är tom, skriv "Inga loggmeddelanden finns."
        // Annars: loopa igenom logMessages och skriv ut varje meddelande.

        if (!logMessages.Any())
        {
            Console.WriteLine("Inga loggmeddelanden finns.");
        }
        else
        {
            int num = 1;
            foreach (string line in logMessages)
            {
                Console.WriteLine($"Log no.{num}: {line}");
                num++;
            }
        }

        // Fråga:
        Console.WriteLine(Environment.NewLine);
        Console.WriteLine("=== Fråga: Varför passar List bra för loggmeddelanden? ===");
        Console.WriteLine(
            "Svar: För att vi kan lägga till eller ta bort element utan att oroa om ordning eller om de finns plats for objektet (dynamisk och ordered)."
        );
    }

    static void ListLab()
    {
        Console.WriteLine("=== List-labb ===");

        List<string> shoppingList = new List<string>();

        PrintListInfo(shoppingList, "Start");

        shoppingList.Add("Mjölk");
        PrintListInfo(shoppingList, "Efter Mjölk");

        shoppingList.Add("Bröd");
        PrintListInfo(shoppingList, "Efter Bröd");

        shoppingList.Add("Smör");
        PrintListInfo(shoppingList, "Efter Smör");

        shoppingList.Add("Ost");
        PrintListInfo(shoppingList, "Efter Ost");

        shoppingList.Add("Yoghurt");
        PrintListInfo(shoppingList, "Efter Yoghurt");

        shoppingList.Remove("Smör");
        PrintListInfo(shoppingList, "Efter Remove");

        // Lägg till minst 4 egna varor med en loop.

        foreach ((string key, Product value) in products)
        {
            shoppingList.Add(value.Name);
        }
        // Skriv ut hela listan.

        foreach (string item in shoppingList)
        {
            Console.WriteLine(item);
        }

        Console.WriteLine(
            "Fråga 1: Vad betyder Count? Svar 1: det är ett nummer som representerar hur många objekt finns i listan."
        );
        Console.WriteLine(
            "Fråga 2: Vad betyder Capacity? Svar 2: det är det totala antalet element som den interna datastrukturen kan innehålla utan att ändra storlek."
        );
        Console.WriteLine(
            "Fråga 3: Varför ökar inte Capacity med exakt 1 varje gång?Svar 3: Enkelt sagt, det är för optimizations skull; eftersom List sitter i heapen, varje gång vi försöker att öka kapacitet, memory allocator behöver att göra ett ny allocation i minnen och kopiera elementer till en ny plats som passar bäst för den situationen. då värden hopper oftast dubbelt med Capacity."
        );

        Console.WriteLine(
            "Fråga 4: Minskar Capacity automatiskt när element tas bort? Svar 4: Nej, tills Listen lever i heapen och inte tas bort via GC, kapacitet kommer inte att minska automatiskt."
        );
    }

    static void PrintListInfo(List<string> list, string message)
    {
        Console.WriteLine($"{message}: Count = {list.Count}, Capacity = {list.Capacity}");
    }

    #endregion

    #region Array

    // ============================================================
    // DEL 5 - ARRAY
    // ============================================================

    static void ArrayLab()
    {
        Console.WriteLine("=== Array-labb ===");

        string[] weekdays = ["Måndag", "Tisdag", "Onsdag", "Torsdag", "Fredag"];

        // Skriv ut alla veckodagar med en for-loop.
        // Tips: använd weekdays.Length för att veta hur många element det finns.
        Console.WriteLine("veckodagar med for:");
        for (int i = 0; i < weekdays.Length; i++)
        {
            Console.WriteLine(weekdays[i]);
        }

        // Skriv ut alla veckodagar med foreach.
        Console.WriteLine("veckodagar med foreach:");
        foreach (string day in weekdays)
        {
            Console.WriteLine(day);
        }

        Console.WriteLine(
            "Fråga 1: När passar en array bättre än en List? Svar 1: När vi vet exakt hur många items som finns i vår kollektion och den begränsningen är viktig för oss; även när vi arbetar med begränsade resurser och varje byte i minnen är värdefullt :)"
        );

        Console.WriteLine(
            "Fråga 2: Vad händer om du försöker skriva weekdays[5]? Svar 2: Vi kommer att ha ett exception (out of boundary troligen), appen kommer att crasha om man hanterar inte detta."
        );

        Console.WriteLine(
            "Fråga 3: Varför måste arrayens storlek anges från början? Svar 3: Jämfört med List är Array mer effektiva på grund av att de är statiska till sin natur, vilket innebär att det allocated memory kommer inte att förändras när det har skapat."
        );
    }

    #endregion

    #region Blandat_Stack_Heap_mm

    // ============================================================
    // DEL 6 - DICTIONARY SOM RÄKNARE
    // ============================================================

    static void WordCountLab()
    {
        Console.WriteLine("=== Dictionary-labb: räkna ord ===");

        Console.WriteLine("Skriv en mening:");
        string text = ReadLine;

        Dictionary<string, int> wordCounts = CountWords(text);

        Console.WriteLine("Resultat:");

        foreach (KeyValuePair<string, int> pair in wordCounts)
        {
            Console.WriteLine($"{pair.Key}: {pair.Value}");
        }

        Console.WriteLine(
            "Fråga: Varför passar Dictionary bra när vi ska räkna ord? Svar: Eftersom nyckelvärdesparet i ordböcker kan lagra \"ord\" som unika nycklar och \"occurrence\" som värde. datastrukturen är också lämplig för att enkelt komma åt varje ord med dess occurrences."
        );
    }

    static Dictionary<string, int> CountWords(string text)
    {
        Dictionary<string, int> wordCounts = new Dictionary<string, int>();

        // Dela upp text i ord med string.Split.
        // Separera på: mellanslag (ett eller flera), punkt, !, ?, :, ;
        // Tips: string[] words = text.Split(new char[] { ' ', '.', '!', '?', ':', ';' },
        //                                   StringSplitOptions.RemoveEmptyEntries);
        //
        // Loopa igenom orden.
        // Gör varje ord till gemener med .ToLower() så att "Hej" och "hej" räknas som samma.
        // Om ordet redan finns i wordCounts → öka värdet med 1.
        // Annars → lägg till ordet med värdet 1.
        string[] words = text.Split(
                new char[] { ' ', '.', '!', '?', ':', ';', ',' },
                StringSplitOptions.RemoveEmptyEntries
            )
            .ToArray();

        foreach (string word in words)
        {
            int occurence = words.Count(word);
            wordCounts[word] = occurence;
        }

        Console.WriteLine(
            "Fråga: Vad är nyckeln och vad är värdet i wordCounts? Svar: key: ord, value: occurrence"
        );

        return wordCounts;
    }

    // ============================================================
    // DEL 7 - PARENTESKONTROLL - Använd lämpliga datastrukturer
    // ============================================================

    static void ParenthesesLab()
    {
        Console.WriteLine("=== Kontrollera parenteser ===");

        // Testfall att prova:
        // ([{}])                         true
        // ({)}                           false
        // List<int> lista = new();       true
        // (]                             false
        // ((()))                         true
        // (()                            false
        // (                              false
        // )                              false
        Console.WriteLine("Skriv en kodrad eller parentessträng:");
        string input = ReadLine;

        bool isCorrect = CheckParentheses(input);

        if (isCorrect)
        {
            Console.WriteLine("Strängen är välformad.");
        }
        else
        {
            Console.WriteLine("Strängen är INTE välformad.");
        }
    }

    static bool CheckParentheses(string text)
    {
        // Använd en Stack<char> och en Dictionary<char, char>.
        //
        // Tips Dictionary:
        // Låt dictionaryn mappa varje stängande parentes till sin matchande öppnare.
        // Det gör matchningskontrollen till en enkel uppslagning istället för flera if-satser.
        //
        // Tips Stack:
        // Stacken håller reda på vilka öppnare du sett men ännu inte stängt.
        // Tänk på vad LIFO innebär här — varför är det precis rätt egenskap för det här problemet?
        //

        Stack<char> openingParentheses = new Stack<char>();
        Dictionary<char, char> ruleSet = new Dictionary<char, char>
        {
            ['{'] = '}',
            ['['] = ']',
            ['('] = ')',
            ['<'] = '>',
        };

        foreach (char c in text)
        {
            if ("{[(<".Contains(c))
            {
                openingParentheses.Push(c);
            }
            else if (">)]}".Contains(c))
            {
                if (ruleSet[openingParentheses.Peek()] == c)
                {
                    openingParentheses.Pop();
                }
            }
        }

        Console.WriteLine(
            "Fråga: Varför är Dictionary + Stack bättre än bara Stack med if/else för matchningen? Svar: För att den är mer läsbar och mer maintainable"
        );

        return !openingParentheses.Any();
    }

    // ============================================================
    // DEL 8 - STACKEN OCH HEAPEN
    // ============================================================

    static void MemoryLab()
    {
        Console.WriteLine("=== Value type: int ===");

        int number1 = 10;
        int number2 = number1;

        number2 = 99;

        Console.WriteLine($"number1: {number1}");
        Console.WriteLine($"number2: {number2}");

        Console.WriteLine();
        Console.WriteLine("=== Value type: struct ===");

        ScoreValue score1 = new ScoreValue(10);
        ScoreValue score2 = score1;

        score2.Points = 99;

        Console.WriteLine($"score1.Points: {score1.Points}");
        Console.WriteLine($"score2.Points: {score2.Points}");

        Console.WriteLine();
        Console.WriteLine("=== Reference type: class ===");

        ScoreReference refScore1 = new ScoreReference(10);
        ScoreReference refScore2 = refScore1;

        refScore2.Points = 99;

        Console.WriteLine($"refScore1.Points: {refScore1.Points}");
        Console.WriteLine($"refScore2.Points: {refScore2.Points}");

        Console.WriteLine();
        Console.WriteLine("=== Reference type: Product ===");

        Product product1 = new Product("KAF", "Kaffe", 15, 20);
        Product product2 = product1;

        product2.Stock = 0;

        Console.WriteLine(product1);
        Console.WriteLine(product2);

        Console.WriteLine(
            "Fråga 1: Varför ändras inte number1 när number2 ändras? Svar 1: Because int is Value Type and it is declared directly and not by instantiation of another reference type, it sits in the stack as we know exact amount of memory required for it, so when we assign num 2 to num 1, it copies the value."
        );

        Console.WriteLine(
            "Fråga 2: Varför ändras inte score1.Points när score2.Points ändras? Svar 2: Same as integers in last example, Structs are also sitting in stack, thus it copies(clones) itself and the two have their own existence."
        );

        Console.WriteLine(
            "Fråga 3: Varför ändras product1.Stock när product2.Stock ändras? Svar 3: Instance of classes on the other hand, are Reference types, meaning that the actual value of the created instance is on the heap and we store a pointer in stack that refers to the actual data. So by just simply assigning a new variable to the instance, we're just creating a new pointer that refers to the same data in the heap."
        );

        Console.WriteLine(
            "Fråga 4: Är Product en value type eller reference type? Svar 4: Reference type"
        );

        Console.WriteLine(
            "Fråga 5: Vad ligger på heapen i Product-exemplet? Svar 5: all of the data that we created in it's class, only the pointer of its instance is at stack."
        );

        //
        Console.WriteLine(
            "Fråga 6: Vad innebär det att två variabler kan peka på samma objekt? Svar 6: it means that the object(instance) is the sole data in the heap. As an analogy of object as a kite and its string as pointer, it means that two strings are attached to same kite."
        );

        //
        Console.WriteLine(
            "Fråga 7: Vad är skillnaden mellan stacken i minnet och Stack<T> som datastruktur? Svar 7: Stack in the memory is a part of hardware inside the RAM, Stack<T> is a generic data structure that replicates the behavior of physical stack (LIFO); but still it's going to be created on the heap like all other objects"
        );
    }

    #endregion

    #region ExtraUppgifter


    // ============================================================
    // DEL 9 - REKURSION OCH ITERATION EXTRA om tid finns
    // ============================================================

    static void RecursionLab()
    {
        Console.WriteLine("=== Rekursion och iteration ===");

        Console.Write("Ange n: ");

        if (!int.TryParse(ReadLine, out int n))
        {
            Console.WriteLine("Du måste skriva ett heltal.");
            return;
        }

        if (n <= 0)
        {
            Console.WriteLine("n måste vara större än 0.");
            return;
        }

        Console.WriteLine();
        Console.WriteLine($"RecursiveOdd({n}) = {RecursiveOdd(n)}");

        // TODO:
        // När du har implementerat metoderna nedan kan du avkommentera raderna.

        // Console.WriteLine($"RecursiveEven({n}) = {RecursiveEven(n)}");
        // Console.WriteLine($"IterativeEven({n}) = {IterativeEven(n)}");
        // Console.WriteLine($"FactorialRecursive({n}) = {FactorialRecursive(n)}");
        // Console.WriteLine($"SumRecursive({n}) = {SumRecursive(n)}");
        // Console.WriteLine($"SumIterative({n}) = {SumIterative(n)}");
        // Console.WriteLine($"FibonacciRecursive({n}) = {FibonacciRecursive(n)}");
        // Console.WriteLine($"FibonacciIterative({n}) = {FibonacciIterative(n)}");

        Console.WriteLine();
        Console.WriteLine("Trace av rekursion:");
        RecursiveOddWithTrace(n);

        Console.WriteLine();
        Console.WriteLine("Trace med indrag (visar rekursionsdjup):");
        RecursiveOddWithDepth(n, 0);

        // Fråga 1:
        // Vad är ett basfall?
        Console.WriteLine("Svar 1: TODO - skriv ditt svar här");

        // Fråga 2:
        // Varför måste en rekursiv metod ha ett basfall?
        Console.WriteLine("Svar 2: TODO - skriv ditt svar här");

        // Fråga 3:
        // Vad händer på stacken när en metod anropar sig själv?
        Console.WriteLine("Svar 3: TODO - skriv ditt svar här");

        // Fråga 4:
        // Vilken version är mest minnesvänlig: rekursion eller iteration? Varför?
        Console.WriteLine("Svar 4: TODO - skriv ditt svar här");
    }

    static int RecursiveOdd(int n)
    {
        if (n <= 0)
        {
            throw new ArgumentException("n måste vara större än 0.");
        }

        if (n == 1)
        {
            return 1;
        }

        return RecursiveOdd(n - 1) + 2;
    }

    static int RecursiveEven(int n)
    {
        // TODO:
        // Om n <= 0, kasta ArgumentException med meddelandet "n måste vara större än 0."
        // Om n == 1, returnera 2.
        // Annars returnera RecursiveEven(n - 1) + 2.
        //
        // Exempel:
        // RecursiveEven(1) = 2
        // RecursiveEven(2) = 4
        // RecursiveEven(3) = 6

        return 0;
    }

    static int IterativeEven(int n)
    {
        // TODO:
        // Om n <= 0, kasta ArgumentException.
        // Använd en for-loop för att räkna fram det n:te jämna talet.
        //
        // Exempel:
        // IterativeEven(1) = 2
        // IterativeEven(2) = 4
        // IterativeEven(3) = 6

        return 0;
    }

    static int FactorialRecursive(int n)
    {
        // TODO:
        // Fakultet:
        // 5! = 5 * 4 * 3 * 2 * 1 = 120
        //
        // Om n < 0, kasta ArgumentException.
        // Om n == 0 eller n == 1, returnera 1.
        // Annars returnera n * FactorialRecursive(n - 1).

        return 0;
    }

    static int SumRecursive(int n)
    {
        // TODO:
        // Summera alla tal från 1 till n med rekursion.
        //
        // SumRecursive(5)
        // = 5 + 4 + 3 + 2 + 1
        // = 15

        return 0;
    }

    static int SumIterative(int n)
    {
        // TODO:
        // Summera alla tal från 1 till n med en loop.

        return 0;
    }

    static int FibonacciRecursive(int n)
    {
        // TODO:
        // Fibonacci:
        // 0, 1, 1, 2, 3, 5, 8, 13 ...
        //
        // Om n < 0, kasta ArgumentException.
        // Om n == 0, returnera 0.
        // Om n == 1, returnera 1.
        // Annars returnera FibonacciRecursive(n - 1) + FibonacciRecursive(n - 2).

        return 0;
    }

    static int FibonacciIterative(int n)
    {
        // TODO:
        // Implementera Fibonacci med loop.
        // Denna version ska vara mer minnesvänlig än den rekursiva.

        return 0;
    }

    static int RecursiveOddWithTrace(int n)
    {
        Console.WriteLine($"Anropar RecursiveOddWithTrace({n})");

        if (n == 1)
        {
            Console.WriteLine("Basfall nått. Returnerar 1.");
            return 1;
        }

        int result = RecursiveOddWithTrace(n - 1) + 2;

        Console.WriteLine($"RecursiveOddWithTrace({n}) returnerar {result}");

        return result;
    }

    static int RecursiveOddWithDepth(int n, int depth)
    {
        string indentation = new string(' ', depth * 2);

        Console.WriteLine($"{indentation}RecursiveOddWithDepth({n})");

        // TODO:
        // Lägg till basfall: om n == 1, skriv ut med indrag att basfallet nåtts och returnera 1.
        // Annars: anropa RecursiveOddWithDepth(n - 1, depth + 1) rekursivt.
        // Spara resultatet, skriv ut med indrag vad metoden returnerar, och returnera resultatet.
        // Jämför utskriften med RecursiveOddWithTrace — vad tillför indraget?

        return 0;
    }

    // ============================================================
    // DEL 10 - FILHANTERING, EXTRA
    // ============================================================

    static void SaveLogToFile()
    {
        // TODO:
        // Kontrollera om logMessages är tom — skriv meddelande om den är det.
        // Annars: spara alla loggmeddelanden till en fil som heter "logg.txt".
        // Skriv ut hur många rader som sparades och var filen finns.
        //
        // Tips:
        // File.WriteAllLines("logg.txt", logMessages);
        // Console.WriteLine($"Sparade {logMessages.Count} rader till logg.txt");

        Console.WriteLine("TODO: Implementera SaveLogToFile.");
    }

    #endregion
}
