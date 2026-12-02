using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.SqlTypes;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Unicode;
using System.IO;
using System.Globalization;
using System.Threading.Tasks;
class Program
{
    static Dictionary<string, (string name, decimal price, int stock)> products =
        new Dictionary<string, (string, decimal, int)>(StringComparer.OrdinalIgnoreCase)
        {
            {"ESP", ("Espresso          ", 2.20m, 40)},
            {"CAP", ("Cappuccino        ", 3.30m, 39)},
            {"LAT", ("Latte             ", 3.50m, 40)},
            {"THE", ("Thee              ", 2.00m, 30)},
            {"MUF", ("Muffin            ", 2.75m, 20)},
            {"BRD", ("Broodje Kaas      ", 3.10m, 18)},
            {"SUI", ("Suikerbrood       ", 2.20m, 20)},
            {"KOF", ("Koffie            ", 1.80m, 15)},
            {"DON", ("Donuts            ", 3.50m, 27)},
            {"CHE", ("Cheesecake        ", 4.50m, 28)},
            {"VIS", ("Broodje Vis       ", 6.10m, 40)},
            {"KIP", ("Broodje kip       ", 6.00M, 45)},
            {"CHC", ("Chockolade Broodje", 3.20m, 50)},
            {"CRO", ("Croissant         ", 2.90m, 33)},
       };
    static decimal dayRevenue = 0m;
    static int totalBestellingen = 0;
    static readonly string ProductFilePath = "products.txt";
    static bool _productsLoaded = false;
    static void SaveProducts()
    {
        try
        {
            var lines = new List<string>();
            foreach (var kvp in products)
            {
                string code = kvp.Key.Trim();
                string name = kvp.Value.name.Replace("│", "/").Trim();
                string price = kvp.Value.price.ToString(CultureInfo.InvariantCulture);
                string stock = kvp.Value.stock.ToString();
                lines.Add($"{code}│{name}│{price}│{stock}");
            }
            File.WriteAllLines(ProductFilePath, lines);
            centermessage($"Producten opgeslagen naar {ProductFilePath}");
            Task.Delay(500).Wait();
        }
        catch (Exception ex)
        {
            centermessage($"Fout bij opslaan producten: {ex.Message}");
            Task.Delay(500).Wait();
        }
    }
    static void LoadProducts()
    {
        try
        {
            if (!File.Exists(ProductFilePath))
            {
                centermessage("products.txt niet gevonden. Standaard voorraad/prijzen worden gebruikt.");
                Task.Delay(1500).Wait();
                return;
            }
            var lines = File.ReadAllLines(ProductFilePath);
            int loaded = 0;
            foreach (var line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                var parts = line.Split('│');
                if (parts.Length != 4) continue;
                string code = parts[0].Trim();
                string name = parts[1].Trim();
                if (!decimal.TryParse(parts[2].Trim(), 
                        NumberStyles.Number,
                        CultureInfo.InvariantCulture,
                        out decimal price))
                    continue;
                if (!int.TryParse(parts[3].Trim(), out int stock))
                    continue;
                if (products.ContainsKey(code))
                {
                    products[code] = (name.PadRight(18), price, stock);
                    loaded++;
                }
            }
            centermessage($"Producten ingelezen ({loaded} items) uit {ProductFilePath}");
            Task.Delay(1500).Wait();
        }
        catch (Exception ex)
        {
            centermessage($"Fout bij inlezen producten: {ex.Message}");
            centermessage("App blijft werken met standaard voorraad/prijzen.");
            Task.Delay(2000).Wait();
        }
    }
    static void line(LineStyle style = LineStyle.Normal, char symbol = '─')
    {
        int windowwidth = Console.WindowWidth - 2;
        char sidesymbol1, sidesymbol2;
        switch (style)
        {
            case LineStyle.Top:
                sidesymbol1 = '┌'; sidesymbol2 = '┐'; break;
            case LineStyle.Bottom:
                sidesymbol1 = '└'; sidesymbol2 = '┘'; break;
            case LineStyle.Normal:
                sidesymbol1 = '├'; sidesymbol2 = '┤'; break;
            case LineStyle.StaticLine:
                sidesymbol1 = symbol; sidesymbol2 = symbol; break;
            case LineStyle.Light:
                sidesymbol1 = '│';
                sidesymbol2 = '│';
                symbol = ' ';
                break;
            case LineStyle.Lightest:
                sidesymbol1 = ' ';
                sidesymbol2 = ' ';
                symbol = ' ';
                break;
            default:
                sidesymbol1 = '├'; sidesymbol2 = '┤'; break;
        }
        Console.Write(sidesymbol1);
        Console.Write(new string(symbol, windowwidth));
        Console.WriteLine(sidesymbol2);
    }
    static int verkochteitems = 0;
    static string Centerread(char inputType = 'k', int generalimputlength = 1, char symbol = ' ', char symbol2 = ' ', LineStyle style = LineStyle.Normal)
    {
        int windowwidth = Console.WindowWidth - 2;
        char sidesymbol1, sidesymbol2, spacesymbol;
        switch (style)
        {
            case LineStyle.Top:
                symbol = '─'; sidesymbol1 = '┌'; sidesymbol2 = '┐'; spacesymbol = '─'; break;
            case LineStyle.Bottom:
                symbol = '─'; sidesymbol1 = '└'; sidesymbol2 = '┘'; spacesymbol = '─'; break;
            case LineStyle.Line:
                symbol = '─'; sidesymbol1 = '├'; sidesymbol2 = '┤'; spacesymbol = '─'; break;
            case LineStyle.StaticLine:
                symbol = '─'; sidesymbol1 = symbol; sidesymbol2 = symbol; spacesymbol = '─'; break;
            case LineStyle.Tops:
                symbol = '─'; sidesymbol1 = '┌'; sidesymbol2 = '┐'; spacesymbol = ' '; break;
            case LineStyle.Bottoms:
                symbol = '─'; sidesymbol1 = '└'; sidesymbol2 = '┘'; spacesymbol = ' '; break;
            case LineStyle.Lines:
                symbol = '─'; sidesymbol1 = '├'; sidesymbol2 = '┤'; spacesymbol = ' '; break;
            case LineStyle.StaticLines:
                symbol = '─'; sidesymbol1 = symbol; sidesymbol2 = symbol; spacesymbol = ' '; break;
            case LineStyle.Lightest:
                symbol = ' '; sidesymbol1 = symbol; sidesymbol2 = sidesymbol1; spacesymbol = ' '; break;
            default:
                sidesymbol1 = symbol == ' ' ? '│' : '|';
                sidesymbol2 = symbol == ' ' ? '│' : '|';
                spacesymbol = ' ';
                break;
        }
        int estimatedWidth = (inputType == 'l' && generalimputlength > 0) ? generalimputlength : 10;
        estimatedWidth = Math.Min(Math.Max(1, estimatedWidth), Math.Max(1, windowwidth));
        int maxChars = estimatedWidth;
        int totalFillerWidth = Math.Max(0, windowwidth - estimatedWidth);
        int leftFillerWidth = totalFillerWidth / 2;
        int rightFillerWidth = totalFillerWidth - leftFillerWidth;
        Console.Write(sidesymbol1);
        Console.Write(new string(symbol, leftFillerWidth));
        int inputStartPos = Console.CursorLeft;
        int inputRow = Console.CursorTop;
        Console.Write(new string(' ', estimatedWidth));
        Console.Write(new string(symbol2, rightFillerWidth));
        Console.WriteLine(sidesymbol2);
        Console.SetCursorPosition(inputStartPos, inputRow);
        string input = "";
        if (inputType == 'k')
        {
            var key = Console.ReadKey(intercept: true);
            if (!char.IsControl(key.KeyChar))
            {
                input = key.KeyChar.ToString();
                int contentLen = 1;
                int leading = Math.Max(0, (estimatedWidth - contentLen) / 2);
                int writePos = inputStartPos + leading;
                Console.SetCursorPosition(inputStartPos, inputRow);
                Console.Write(new string(' ', estimatedWidth));
                Console.SetCursorPosition(writePos, inputRow);
                Console.Write(key.KeyChar);
            }
            if (inputRow + 1 >= Console.BufferHeight)
            {
                Console.WriteLine();
                Console.SetCursorPosition(0, Console.CursorTop);
            }
            else
            {
                Console.SetCursorPosition(0, inputRow + 1);
            }
        }
        else
        {
            var buffer = new StringBuilder();
            while (true)
            {
                var keyInfo = Console.ReadKey(intercept: true);
                if (keyInfo.Key == ConsoleKey.Enter) break;
                else if (keyInfo.Key == ConsoleKey.Escape) { buffer.Clear(); break; }
                else if (keyInfo.Key == ConsoleKey.Backspace) { if (buffer.Length > 0) buffer.Length--; }
                else
                {
                    char c = keyInfo.KeyChar;
                    if (!char.IsControl(c))
                    {
                        if (buffer.Length < maxChars) buffer.Append(c);
                    }
                }
                string display = buffer.ToString();
                int displayLen = Math.Min(display.Length, estimatedWidth);
                int leading = Math.Max(0, (estimatedWidth - displayLen) / 2);
                int writePos = inputStartPos;
                Console.SetCursorPosition(writePos, inputRow);
                Console.Write(new string(' ', estimatedWidth));
                if (displayLen > 0)
                {
                    string toShow = display.Length > estimatedWidth
                        ? display.Substring(display.Length - displayLen, displayLen)
                        : display.Substring(0, displayLen);
                    Console.SetCursorPosition(writePos + leading, inputRow);
                    Console.Write(toShow);
                }
                int caretPos = writePos + leading + displayLen;
                if (caretPos > writePos + estimatedWidth) caretPos = writePos + estimatedWidth;
                Console.SetCursorPosition(caretPos, inputRow);
            }
            Console.SetCursorPosition(0, inputRow + 1);
            input = buffer.ToString();
        }
        return input?.Trim() ?? "";
    }
    enum LineStyle { Normal, Top, Bottom, Line, StaticLine, Light, Tops, Bottoms, Lines, StaticLines, Lightest }
    // centered messages
    static void centermessage(string message, char symbol = ' ', char symbol2 = ' ', LineStyle style = LineStyle.Normal)
    {
        int windowwidth = Console.WindowWidth - 2;
        char sidesymbol1, sidesymbol2, spacesymbol;
        switch (style)
        {
            case LineStyle.Top:
                symbol = '─'; sidesymbol1 = '┌'; sidesymbol2 = '┐'; spacesymbol = '─'; break;
            case LineStyle.Bottom:
                symbol = '─'; sidesymbol1 = '└'; sidesymbol2 = '┘'; spacesymbol = '─'; break;
            case LineStyle.Line:
                symbol = '─'; sidesymbol1 = '├'; sidesymbol2 = '┤'; spacesymbol = '─'; break;
            case LineStyle.StaticLine:
                symbol = '─'; sidesymbol1 = symbol; sidesymbol2 = symbol; spacesymbol = '─'; break;
            case LineStyle.Tops:
                symbol = '─'; sidesymbol1 = '┌'; sidesymbol2 = '┐'; spacesymbol = ' '; break;
            case LineStyle.Bottoms:
                symbol = '─'; sidesymbol1 = '└'; sidesymbol2 = '┘'; spacesymbol = ' '; break;
            case LineStyle.Lines:
                symbol = '─'; sidesymbol1 = '├'; sidesymbol2 = '┤'; spacesymbol = ' '; break;
            case LineStyle.StaticLines:
                symbol = '─'; sidesymbol1 = symbol; sidesymbol2 = symbol; spacesymbol = ' '; break;
            case LineStyle.Lightest:
                symbol = ' '; sidesymbol1 = symbol; sidesymbol2 = sidesymbol1; spacesymbol = ' '; break;
            default:
                sidesymbol1 = symbol == ' ' ? '│' : '|';
                sidesymbol2 = symbol == ' ' ? '│' : '|';
                spacesymbol = ' ';
                break;
        }
        if (symbol != ' ' && symbol2 == ' ') symbol2 = symbol;
        int totalFillerWidth = windowwidth - message.Length;
        if (totalFillerWidth < 0)
        {
            message = message.Substring(0, windowwidth);
            totalFillerWidth = 0;
        }
        if (spacesymbol != ' ')
        {
            message = message.Replace(' ', spacesymbol);
        }
        int rightFillerWidth = totalFillerWidth / 2;
        int leftFillerWidth = totalFillerWidth - rightFillerWidth;
        Console.Write(sidesymbol1);
        Console.Write(new string(symbol, leftFillerWidth));
        Console.Write(message);
        Console.Write(new string(symbol2, rightFillerWidth));
        Console.WriteLine(sidesymbol2);
    }
    static Dictionary<string, (string naam, int quantity, decimal price)> bestellingqty = new Dictionary<string, (string, int, decimal)>();
    static Dictionary<string, (string naam, int quantity, decimal price)> oldbestellingqty = new Dictionary<string, (string, int, decimal)>();
    static void LogBestelling(decimal totaalIncl)
    {
        string filePath = "bestellingen.txt";
        try
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"=== {DateOnly.FromDateTime(DateTime.Today)} ===");
            sb.AppendLine($"Datum/Tijd: {TimeOnly.FromDateTime(DateTime.Now)}");
            sb.AppendLine("Producten:");
            sb.AppendLine("--------------------------------------------------");
            foreach (var item in tempbestellingqty)
            {
                sb.AppendLine($" - {item.Value.quantity}x {item.Value.naam} = €{item.Value.price,6:F2}");
            }
            sb.AppendLine("--------------------------------------------------");
            sb.AppendLine($"Totaal incl. btw: €{totaalIncl:F2}");
            sb.AppendLine("--------------------------------------------------");
            sb.AppendLine();

            File.AppendAllText(filePath, sb.ToString());
        }
        catch (Exception ex)
        {
            centermessage($"Fout bij opslaan bestelling: {ex.Message}");
        }
    }
    static Dictionary<string, (string naam, int quantity, decimal price)> tempbestellingqty = new Dictionary<string, (string, int, decimal)>();
    // Functionaliteit: vorige dagoverzichten zien
    static void vorigedagoverzichten()
    {
        string folderpath = "./Dagoverzichten/";
        string[] allfiles = Directory.GetFiles(folderpath, "Dagoverzicht-*.txt");
        DateOnly today = DateOnly.FromDateTime(DateTime.Now);
        string[] txtfile = string.Empty.Split('\n');
        string input = "";
        string dateinput = "";
        while (true)
        {
            Console.Clear();
            centermessage("Vorige dagoverzichten", ' ', ' ', LineStyle.Top);
            line();
            line(LineStyle.Light);
            centermessage("Beschikbare dagoverzichten:", ' ', ' ', LineStyle.Lines);
            foreach (var file in allfiles)
            {
                centermessage(Path.GetFileName(file), ' ', ' ', LineStyle.Normal);
            }
            line();
            centermessage("wilt u en volle datum invullen?");
            centermessage("J / N", ' ', ' ', LineStyle.Lines);
            line(LineStyle.Bottom);
            input = Centerread('k', 0, ' ', ' ', LineStyle.Lightest).ToUpper();
            if (input == "J")
            {
                centermessage("Voer de datum in (DD-MM-YYYY):", ' ', ' ', LineStyle.Tops);
                dateinput = Centerread('l', 10).Trim();
                break;
            }
            else if (input == "N")
            {
                centermessage("Voer de aantal dagen terug in:", ' ', ' ', LineStyle.Tops);
                dateinput = Centerread('l', 2).Trim();
                break;
            }
            else
            {
                centermessage("Ongeldige invoer!", ' ', ' ', LineStyle.Tops);
                centermessage("probeer het opnieuw.", ' ', ' ', LineStyle.Bottoms);
                Task.Delay(2000).Wait();
            }
        }
        if (input == "J")
        {
            try
            {
                txtfile = File.ReadAllLines($"{folderpath}Dagoverzicht-{dateinput}.txt");
            }
            catch (FileNotFoundException)
            {
                centermessage("Bestand niet gevonden voor de opgegeven datum.");
                TerugNaarMenu();
                return;
            }
        }
        else if (input == "N")
        {
            try
            {
                txtfile = File.ReadAllLines($"{folderpath}Dagoverzicht-{today.AddDays(-int.Parse(dateinput)).ToString("dd-MM-yyyy")}.txt");
            }
            catch (FileNotFoundException)
            {
                centermessage("Bestand niet gevonden voor de opgegeven datum.");
                TerugNaarMenu();
                return;
            }
            catch (Exception ex)
            {
                centermessage($"Foutte input: {ex.Message}");
                TerugNaarMenu();
            }
        }
        foreach (var l in txtfile)
        {
            centermessage(l, ' ', ' ', LineStyle.Normal);
        }
        TerugNaarMenu();
    }
    // Functionaliteit: Dagoverzicht opslaan
    static void dagoverzichtopslaan()
    {
        string folderpath = "./Dagoverzichten/";
        DateOnly today = DateOnly.FromDateTime(DateTime.Now);
        List<string> dagoverzichtdata = new List<string>
        {
            $"Dagoverzicht-{today.ToString("dd-MM-yyyy")}",
            $"Omzet vandaag (incl. btw): €{dayRevenue:F2}",
            $"Aantal verkocht items : {verkochteitems}",
            $"Aantal bestellingen : {totalBestellingen} ", 
            "Meest verkochte items:",
            "┌────┬────────────────────┬──────────────────┐"
        };
        var meestVerkocht = oldbestellingqty
            .OrderByDescending(x => x.Value.quantity)
            .Take(5);
        foreach (var p in meestVerkocht)
            dagoverzichtdata.Add($"│{p.Key} │ {p.Value.naam} │ voorraad: {p.Value.quantity,4}x  │");
        dagoverzichtdata.Add("└────┴────────────────────┴──────────────────┘");
        try
        {
            File.WriteAllLines($"{folderpath}Dagoverzicht-{today.ToString("dd-MM-yyyy")}.txt", dagoverzichtdata);
        }
        catch (Exception ex)
        {
            centermessage($"Fout bij opslaan dagoverzicht: {ex.Message}");
            TerugNaarMenu();
            return;
        }
        centermessage("Dagoverzicht opgeslagen!");
    }
    static int currentnumber = 0;
    // Functionaliteit: Bestelling invoeren
    static void BestellingenInvoeren()
    {
        decimal totalIncl = 0m;
        int qty = 0;
        string code = "";
        while (true)
        {
            code = "";
            qty = 0;
            Console.Clear();
            centermessage("Bestelling invoeren", ' ', ' ', LineStyle.Tops);
            centermessage("────┬────────────────────┬───────┬───────────────", ' ', ' ', LineStyle.Line);
            foreach (var p in products)
                centermessage($"{p.Key} │ {p.Value.name} │ €{p.Value.price:F2} │ voorraad: {p.Value.stock, 4}");
            centermessage("────┴────────────────────┴───────┴───────────────", ' ', ' ', LineStyle.Line);
            if (tempbestellingqty?.Count > 0)
            {
                decimal orderprice = 0.00m;
                centermessage("Orderlijst:");
                centermessage("───────────────────┬─────┬───────", ' ', ' ', LineStyle.Line);
                foreach (var orders in tempbestellingqty)
                {
                    centermessage($"{orders.Value.naam} │ {orders.Value.quantity, 3} │ {orders.Value.price, 6:F2}");
                }
                centermessage("───────────────────┴─────┴───────", ' ', ' ', LineStyle.Line);
                foreach (var price in tempbestellingqty)
                {
                    orderprice += price.Value.price;
                }
                centermessage($"Totaal: {orderprice}");
                line();
            }
            centermessage("Productcode ('KLR' om te stoppen):");
            code = Centerread('l', 3).Trim();
            if (code.Equals("KLR", StringComparison.OrdinalIgnoreCase))
                break;

            if (code == "")
            {
                centermessage("Geen product code");
                TerugNaarMenu();
            }
            if (!products.ContainsKey(code))
            {
                centermessage("Onbekende productcode!");
                continue;
            }
            int qtty = 0;
            centermessage("Aantal:");
            if (!int.TryParse(Centerread('l', 2), out qtty) || qtty <= 0)
            {
                centermessage("Ongeldig aantal!");
                continue;
            }
            var pcheck = products[code];
            if (qtty > pcheck.stock)
            {
                centermessage($"Niet genoeg voorraad (beschikbaar: {pcheck.stock, 4})!");
                continue;
            }
            else
            {
                var truestock = products[code].stock - qtty;
                products[code] = (products[code].name, products[code].price, truestock);
            }
            qty += qtty;
            centermessage($"Toegevoegd: {qtty}x {products[code].name}");
            if (tempbestellingqty.ContainsKey(code))
            {
                var existing = tempbestellingqty[code];
                tempbestellingqty[code] = (existing.naam, existing.quantity + qty, existing.price + (products[code].price * qty));
                continue;
            }
            else
            {
                tempbestellingqty.Add(code, (products[code].name, qty, products[code].price * qty));
            }

            if (tempbestellingqty.Count == 0)
            {
                centermessage("Bestelling geannuleerd (geen producten)");
                return;
            }
        }
        // Overzicht
        Console.Clear();
        centermessage("Overzicht bestelling", ' ', ' ', LineStyle.Tops);
        centermessage("───────────────────┬─────┬───────", ' ', ' ', LineStyle.Line);
        decimal subtotal = 0m;
        foreach (var item in tempbestellingqty)
        {
            var p = products[item.Key];
            subtotal = p.price * item.Value.quantity;
            totalIncl += subtotal;
            centermessage($"{item.Value.naam} │ {item.Value.quantity,3} │ {p.price, 6:F2}");
        }
        decimal totalExcl = totalIncl / 1.09m;
        decimal vat = totalIncl - totalExcl;
        centermessage("───────────────────┴─────┴───────", ' ', ' ', LineStyle.Line);
        centermessage($"Subtotaal excl. btw: €{totalExcl:F2}");
        centermessage($"Btw 9%: €{vat:F2}");
        centermessage($"Totaal: €{totalIncl:F2}");
        line();
        centermessage("Heeft u de R&T app?");
        centermessage("Bevestigen (J / N)");
        string app = Centerread().ToUpper();
        line();
        bool BEANS = false;
        while (!BEANS)
        {
            if (app == "J")
            {
                centermessage("U krijgt korting");
                decimal discount = totalIncl * 0.10m;
                decimal newtotal = totalIncl - discount;
                centermessage($"U heeft €{discount:F2} korting gekregen.");
                totalIncl = newtotal;
                totalExcl = totalIncl / 1.09m;
                vat = totalIncl - totalExcl;
                centermessage($"Nieuw totaal: {totalExcl:F2}");
                centermessage($"Totaal incl. btw: €{totalIncl:F2}");
                centermessage($"BTW: €{vat:F2}");
                BEANS = true;
            }
            else if (app == "N")
            {
                centermessage("U krijgt geen korting");
                BEANS = true;
            }
            else
            {
                centermessage("Invalid input");
                break;
            }
        }
        line();
        centermessage("Wilt u een Extraatje geven?");
        centermessage("Bevestigen (J / N)");
        string BEANSTHESECOND = Centerread().ToUpper();
        decimal tip = 0;
        decimal customTip = 0;
        if (BEANSTHESECOND == "J")
        {
            centermessage("Hoeveel wilt u geven?");
            line();
            centermessage("1. 5%");
            centermessage("2. 10%");
            centermessage("3. 25%");
            centermessage("4. Custom");
            line();
            centermessage("Druk op 1-4 om te selecteren");
            string extraatje = Centerread();
            if (extraatje == "1")
            {
                tip = totalIncl * 0.05m;
                totalIncl += tip;
                centermessage($"U heeft een extraatje van €{tip:F2} gegeven.");
            }
            else if (extraatje == "2")
            {
                tip = totalIncl * 0.10m;
                totalIncl += tip;
                centermessage($"U heeft een extraatje van €{tip:F2} gegeven.");
            }
            else if (extraatje == "3")
            {
                tip = totalIncl * 0.25m;
                totalIncl += tip;
                centermessage($"U heeft een extraatje van €{tip:F2} gegeven.");
            }
            else if (extraatje == "4")
            {
                centermessage("Voer het bedrag in:");
                if (decimal.TryParse(Centerread('l', 5), out customTip) && customTip > 0)
                {
                    totalIncl += customTip;
                    centermessage($"U heeft een extraatje van €{customTip:F2} gegeven.");
                }
                else
                {
                    centermessage("Ongeldig bedrag! Geen extraatje toegevoegd.");
                }
            }
            else
            {
                centermessage("Ongeldige keuze! Geen extraatje toegevoegd.");
            }
        }
        line();
        centermessage($"totaal: {totalExcl:F2}");
        centermessage($"Totaal incl. btw: €{totalIncl:F2}");
        centermessage($"BTW: €{vat:F2}");
        centermessage("Wilt u pinnen of contant betalen?");
        centermessage("P / C of A om te annuleren");
        string betaalmethode = Centerread().ToUpper();
        decimal betaald = 0m;
        string confirm;
        if (betaalmethode == "C")
        {
            while (true)
            {
                centermessage("Bedrag ontvangen (of 'annuleren' om te stoppen):");
                if (decimal.TryParse(Centerread('l', 5), out betaald) && betaald > 0)
                    break;
                centermessage("Ongeldig bedrag!");
                confirm = "n";
            }
            if (betaald < totalIncl)
            {
                decimal tekort = totalIncl - betaald;
                centermessage($"Onvoldoende betaald! Tekort: €{tekort:F2}");
                centermessage("Bestelling geannuleerd - bestelling niet opgeslagen.");
                confirm = "N";
            }
            decimal wisselgeld = betaald - totalIncl;
            centermessage($"Totaal: €{totalIncl:F2}");
            centermessage($"Wisselgeld: €{wisselgeld:F2}");
            centermessage($"Betaald: €{betaald:F2}");
            centermessage("Bestelling verwerkt!", ' ', ' ', LineStyle.Tops);
            confirm = "J";
        }
        else if (betaalmethode == "P")
        {
            centermessage("U heeft gekozen om te pinnen.");
            centermessage("Bestelling verwerkt!", ' ', ' ', LineStyle.Tops);
            confirm = "J";
        }
        else if (betaalmethode == "A")
        {
            centermessage("Bestelling Geanuleerd.");
            confirm = "N";
        }
        else
        {
            centermessage("Ongeldige betaalmethode! Bestelling geannuleerd.");
            confirm = "N";
        }
        if (confirm == "J")
        {
            currentnumber += 1;
            TimeOnly tijd = TimeOnly.FromDateTime(DateTime.Now);
            centermessage($"Ordernummer: {currentnumber}");
            centermessage($"Tijd: {tijd}");
            totalBestellingen += 1;
            dayRevenue += totalIncl;
            centermessage("Bestelling verwerkt!");

            // Merge tempbestellingqty into bestellingqty (accumulate quantities and prices)
            foreach (var item in tempbestellingqty)
            {
                var codeKey = item.Key;
                var t = item.Value;
                if (bestellingqty.ContainsKey(codeKey))
                {
                    var existing = bestellingqty[codeKey];
                    bestellingqty[codeKey] = (
                        existing.naam ?? t.naam,
                        existing.quantity + t.quantity,
                        existing.price + t.price
                    );
                }
                else
                {
                    bestellingqty.Add(codeKey, (t.naam, t.quantity, t.price));
                }
            }
            LogBestelling(totalIncl);
            tempbestellingqty.Clear();
        }
        else
        {
            centermessage("Bestelling geannuleerd.");
            foreach (var kvp in tempbestellingqty)
            {
                products[kvp.Key] = (products[kvp.Key].name, products[kvp.Key].price, products[kvp.Key].stock + kvp.Value.quantity);
            }
            tempbestellingqty.Clear();
        }
        TerugNaarMenu();
    }
    //voorraad
    static void VoorraadBekijken()
    {
        Console.Clear();
        centermessage("Voorraad", ' ', ' ', LineStyle.Top);
        centermessage("────┬────────────────────┬───────────────", ' ', ' ', LineStyle.Line);
        foreach (var p in products)
            centermessage($"{p.Key} │ {p.Value.name} │ voorraad: {p.Value.stock, 4}");
        centermessage("────┴────────────────────┴───────────────", ' ', ' ', LineStyle.Line);
        TerugNaarMenu();
    }
    //verwijdert oudere datums van de bestellingen.txt
    static void Emptybestellingen()
    {
        string filepath = "bestellingen.txt";
        if (File.Exists(filepath))
        {
            DateTime today = DateTime.Today;
            string todayHeader = $"=== {today:yyyy-MM-dd} ===";
            string content = "";
            if (File.Exists(filepath))
            {
                content = File.ReadAllText(filepath);
            }
            var result = new StringBuilder();
            var reader = new StringReader(content);
            string line;
            bool insideOldSection = false;
            bool foundTodaySection = false;
            while ((line = reader.ReadLine()) != null)
            {
                if (IsDateHeader(line, out DateTime headerDate))
                {
                    if (headerDate >= today)
                    {
                        insideOldSection = false;
                        foundTodaySection = true;
                        result.AppendLine(line);
                    }
                    else
                    {
                        insideOldSection = true;
                    }
                    continue;
                }
                if (!insideOldSection)
                {
                    result.AppendLine(line);
                }
            }
            File.WriteAllText(filepath, result.ToString());
        }
    }
    //checkt voor een tijd
    static bool IsDateHeader(string line, out DateTime date)
    {
        date = DateTime.MinValue;
        if (line.StartsWith("===") && line.EndsWith("==="))
        {
            string datePart = line.Substring(4, line.Length - 8).Trim();
            if (DateTime.TryParse(datePart, out date))
            {
                return true;
            }
        }
        return false;
    }
    //voorraad toev
    static void VoorraadAanvullen()
    {
        Console.Clear();
        centermessage("Voorraad", ' ', ' ', LineStyle.Top);
        centermessage("────┬────────────────────┬───────────────", ' ', ' ', LineStyle.Line);
        foreach (var a in products)
        {
            centermessage($"{a.Key} │ {a.Value.name} │ in stock: {a.Value.stock, 4}");
        }
        centermessage("────┴────────────────────┴───────────────", ' ', ' ', LineStyle.Line);
        centermessage("Voorraad aanvullen");
        line();
        centermessage("Productcode:");
        string code = Centerread('l', 3).Trim();

        if (!products.ContainsKey(code))
        {
            centermessage("Onbekende productcode!");
            TerugNaarMenu();
            return;
        }
        centermessage("Toevoegen (aantal):");
        if (!int.TryParse(Centerread('l', 2), out int qty) || qty <= 0)
        {
            centermessage("Ongeldig aantal!");
            TerugNaarMenu();
            return;
        }
        var p = products[code];
        products[code] = (p.name, p.price, p.stock + qty);
        int toegevoegd = products[code].stock;
        centermessage($"Voorraad bijgewerkt: +{qty}");
        centermessage($"totaal stock: {toegevoegd}");
        TerugNaarMenu();
    }
    //Dagoverzicht
    static void DagoverzichtBekijken()
    {
        Console.Clear();
        centermessage("Dagoverzicht", ' ', ' ', LineStyle.Top);
        line();
        centermessage($"Omzet vandaag (incl. btw): €{dayRevenue:F2}");
        line();
        centermessage($"Aantal verkocht items : {verkochteitems}");
        line();
        centermessage($"Aantal bestellingen : {totalBestellingen} ");
        if (oldbestellingqty.Count > 0)
        {
            ToonMeestVerkochteItems();
        }
        else
        {
            line();
        }
        centermessage("wilt u vorige dagoverzichten bekijken of opslaan?");
        centermessage("O: opslaan");
        centermessage("B: bekijken");
        centermessage("elke andere knop: terug naar het menu");
        line();
        string input = Centerread('k', 0, ' ', ' ', LineStyle.Light);
        if (input.ToUpper() == "O")
        {
            dagoverzichtopslaan();
        }
        else if (input.ToUpper() == "B")
        {
            vorigedagoverzichten();
        }
        TerugNaarMenu();
    }
    //gaat terug naar Main()
    static void TerugNaarMenu()
    {
        line(LineStyle.Light);
        centermessage("Druk op een toets om terug te gaan naar het menu", ' ', ' ', LineStyle.Bottoms);
        Console.ReadKey(intercept: true);
        Main();
    }
    // als er een dagoverzicht van vandaag was slaat hij die op
    static void pullcurrentdagoverzicht()
    {
        string path = "./Dagoverzichten/Dagoverzicht-" + DateOnly.FromDateTime(DateTime.Now).ToString("dd-MM-yyyy") + ".txt";
        if (File.Exists(path))
        {
            oldbestellingqty.Clear();

            string[] lines = File.ReadAllLines(path);
            foreach (var line in lines)
            {
                if (line.StartsWith("Omzet vandaag"))
                {
                    string omzetstr = line.Split('€')[1];
                    dayRevenue = decimal.Parse(omzetstr);
                }
                else if (line.StartsWith("Aantal verkocht items"))
                {
                    string itemsstr = line.Split(':')[1].Trim();
                    verkochteitems = int.Parse(itemsstr);
                }
                else if (line.StartsWith("Aantal bestellingen"))
                {
                    string bestellingenstr = line.Split(':')[1].Trim();
                    totalBestellingen = int.Parse(bestellingenstr);
                }
                else if (line.StartsWith("│"))
                {
                    // Split using the exact separator " │ " so inner spacing in fields is preserved.
                    var parts = line.Split(new[] { " │ " }, StringSplitOptions.None);
                    if (parts.Length >= 3)
                    {
                        string code = parts[0].TrimStart('│'); // remove leading box char
                        string naam = parts[1];
                        string qtyPart = parts[2];
                        qtyPart = qtyPart.EndsWith("│") ? qtyPart.Substring(0, qtyPart.Length - 1) : qtyPart;
                        qtyPart = qtyPart.TrimEnd();
                        var digits = new StringBuilder();
                        foreach (char c in qtyPart)
                        {
                            if (char.IsDigit(c)) digits.Append(c);
                        }
                        int qty = 0;
                        if (!int.TryParse(digits.ToString(), out qty))
                        {
                            qty = 0;
                        }
                        // Estimate stored price: product unit price * qty (fallback 0)
                        decimal price = 0m;
                        if (products.TryGetValue(code, out var prod))
                        {
                            price = prod.price * qty;
                        }
                        if (bestellingqty.ContainsKey(code))
                        {
                            var existing = oldbestellingqty[code];
                            oldbestellingqty[code] = (
                                existing.naam ?? naam,
                                existing.quantity + qty,
                                existing.price + price
                            );
                        }
                        else
                        {
                            oldbestellingqty.Add(code, (naam, qty, price));
                        }
                    }
                }
            }
        }
    }
    static int gonethrough = 0;
    //selectie menu
    static void Main()
    {
        foreach (var p in bestellingqty)
        {
            verkochteitems += p.Value.quantity;
        }
        // Merge bestellingqty into oldbestellingqty, then clear bestellingqty.
        if (bestellingqty.Count > 0)
        {
            foreach (var kvp in bestellingqty)
            {
                var code = kvp.Key;
                var item = kvp.Value;

                if (oldbestellingqty.ContainsKey(code))
                {
                    var existing = oldbestellingqty[code];
                    oldbestellingqty[code] = (
                        existing.naam ?? item.naam,
                        existing.quantity + item.quantity,
                        existing.price + item.price
                    );
                }
                else
                {
                    oldbestellingqty.Add(code, (item.naam, item.quantity, item.price));
                }
            }
            bestellingqty.Clear();
        }
        if (gonethrough == 0)
        {
            pullcurrentdagoverzicht();
            Emptybestellingen();
            gonethrough++;
        }
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.BufferHeight = 100;
        Console.BufferWidth = Console.WindowWidth;
        if (!_productsLoaded)
        {
            _productsLoaded = true;
            LoadProducts();
        }
        Console.Clear();
        centermessage("Menu", ' ', ' ', LineStyle.Top);
        line();
        centermessage("Selecteer wat u nodig hebt", ' ', ' ', LineStyle.Lines);
        line(LineStyle.Light);
        centermessage("1, Bestelling invoeren  ");
        centermessage("2, Voorraad bekijken    ");
        centermessage("3, Voorraad aanvullen   ");
        centermessage("4, Dagoverzicht bekijken");
        centermessage("5, Menu bekijken        ");
        centermessage("0, afsluiten            ");
        line(LineStyle.Light);
        centermessage("Druk op 1-6 om te kiezen of druk op 0 om af te sluiten", ' ', ' ', LineStyle.Bottoms);
        string input = Centerread('k', 0, ' ', ' ', LineStyle.Lightest);
        line(LineStyle.Bottoms);
        if (input == "1")
        {
            BestellingenInvoeren();
        }
        else if (input == "2")
        {
            VoorraadBekijken();
        }
        else if (input == "3")
        {
            VoorraadAanvullen();
        }
        else if (input == "4")
        {
            DagoverzichtBekijken();
        }
        else if (input == "5")
        {
            Menu();
        }
        else if (input == "0")
        {
            SaveProducts();
            dagoverzichtopslaan();
            for (int i = 3; i != -1; i--)
            {
                Console.Clear();
                line(LineStyle.Top);
                centermessage("Afsluiten", ' ', ' ', LineStyle.Line);
                centermessage($"{i}", ' ', ' ', LineStyle.Bottom);
                if (i != 0)
                {
                    Task.Delay(1000).Wait();
                }
            }
            Environment.Exit(0);
        }
        else
        {
            centermessage($"{input} is een fout input. druk iets corrects in.");
            Task.Delay(1000).Wait();
            Main();
        }
    }
    // het menu met prijzen
    static void Menu()
    {
        Console.Clear();
        centermessage("Menu", ' ', ' ', LineStyle.Top);
        centermessage("────┬────────────────────┬─────────────", ' ', ' ', LineStyle.Line);
        foreach (var p in products)
        {
            string instocks = "";
            bool instock = p.Value.stock > 0 ? true : false;
            if (instock)
            {
                instocks = "Ja";
            }
            else
            {
                instocks = "Nee";
            }
            centermessage($"{p.Key} │ {p.Value.name} │ in stock: {instocks}");
        }
        centermessage("────┴────────────────────┴─────────────", ' ', ' ', LineStyle.Bottom);
        Console.ReadKey(intercept: true);
        Main();
    }
    //Toont de meest Verkochte items in dagoverzicht
    static void ToonMeestVerkochteItems()
    {
        line();
        centermessage("Meest verkochte items");
        centermessage("────┬────────────────────┬────────────────", ' ' ,' ', LineStyle.Line);
        var meestVerkocht = oldbestellingqty
            .OrderByDescending(x => x.Value.quantity)
            .Take(5);
        foreach (var p in meestVerkocht)
            centermessage($"{p.Key} │ {p.Value.naam} │ voorraad: {p.Value.quantity,4}x");
        centermessage("────┴────────────────────┴────────────────", ' ', ' ', LineStyle.Line);
    }
}
