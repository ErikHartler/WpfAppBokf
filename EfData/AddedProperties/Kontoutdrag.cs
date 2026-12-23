using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    public partial class Kontoutdrag
    {
        public static List<Kontoutdrag> Population()
        {
            return
            [
                new()
                {
                    ID = 1, Kundnummer = "80005831",
                    Bokforingsdatum = new DateTime(2026, 11, 27),
                    Transaktionsdatum = new DateTime(2026, 11, 27),
                    Valuteringsdatum = new DateTime(2026, 11, 27),
                    Valuta = "SEK", Belopp = -360, MottagandeKontonummer = "54559398",
                    UrsprungligValuta = "SEK", UrsprungligtBelopp = -360,
                    EgenReferens = "ann erik mobil", Transaktionskod = "0",
                    Transaktionstext = "ann erik mobil", Bankgironummer = "54559398", Saldo = 1286539.95,Frankontonummer="1930"
                },
                new()
                {
                    ID = 2, Kundnummer = "80005831",
                    Bokforingsdatum = new DateTime(2026, 11, 26),
                    Transaktionsdatum = new DateTime(2026, 11, 26),
                    Valuteringsdatum = new DateTime(2026, 11, 26),
                    Valuta = "SEK", Belopp = 84730.5, MottagandeKontonummer = "4880886",
                    UrsprungligValuta = "SEK", UrsprungligtBelopp = 84730.5,
                    EgenReferens = "Inbetalningar Bankgiro", Transaktionskod = "0",
                    Transaktionstext = "Inbetalningar Bankgiro", Bankgironummer = "4880886", Saldo = 1286899.95,Frankontonummer="1930"
                },
                new()
                {
                    ID = 3, Kundnummer = "80005831",
                    Bokforingsdatum = new DateTime(2026, 11, 25),
                    Transaktionsdatum = new DateTime(2026, 11, 25),
                    Valuteringsdatum = new DateTime(2026, 11, 25),
                    Valuta = "SEK", Belopp = -7000, MottagandeKontonummer = "6129416515428",
                    UrsprungligValuta = "SEK", UrsprungligtBelopp = -7000,
                    EgenReferens = "månadslön Ann", Transaktionskod = "0",
                    Transaktionstext = "månadslön Ann", Bankgironummer = null, Saldo = 1202169.45,Frankontonummer="1930"
                },
                new()
                {
                    ID = 4, Kundnummer = "80005831",
                    Bokforingsdatum = new DateTime(2026, 11, 25),
                    Transaktionsdatum = new DateTime(2026, 11, 25),
                    Valuteringsdatum = new DateTime(2026, 11, 25),
                    Valuta = "SEK", Belopp = -43000, MottagandeKontonummer = "92351293290",
                    UrsprungligValuta = "SEK", UrsprungligtBelopp = -43000,
                    EgenReferens = "månadslön Erik", Transaktionskod = "0",
                    Transaktionstext = "månadslön Erik", Bankgironummer = null, Saldo = 1209169.45,Frankontonummer="1930"
                },
                new()
                {
                    ID = 5, Kundnummer = "80005831",
                    Bokforingsdatum = new DateTime(2026, 11, 12),
                    Transaktionsdatum = new DateTime(2026, 11, 12),
                    Valuteringsdatum = new DateTime(2026, 11, 12),
                    Valuta = "SEK", Belopp = -83095, MottagandeKontonummer = "50501055",
                    UrsprungligValuta = "SEK", UrsprungligtBelopp = -83095,
                    EgenReferens = "momsdekl Juli - September 2026", Transaktionskod = "0",
                    Transaktionstext = "momsdekl Juli - September 2026", Bankgironummer = "50501055", Saldo = 1252169.45,Frankontonummer="1930"
                },
                new()
                {
                    ID = 6, Kundnummer = "80005831",
                    Bokforingsdatum = new DateTime(2026, 11, 12),
                    Transaktionsdatum = new DateTime(2026, 11, 12),
                    Valuteringsdatum = new DateTime(2026, 11, 12),
                    Valuta = "SEK", Belopp = -41573, MottagandeKontonummer = "50501055",
                    UrsprungligValuta = "SEK", UrsprungligtBelopp = -41573,
                    EgenReferens = "arb g dekl + deb prel skatt", Transaktionskod = "0",
                    Transaktionstext = "arb g dekl + deb prel skatt", Bankgironummer = "50501055", Saldo = 1335264.45,Frankontonummer="1930"
                },
                new()
                {
                    ID = 7, Kundnummer = "80005831",
                    Bokforingsdatum = new DateTime(2026, 11, 3),
                    Transaktionsdatum = new DateTime(2026, 11, 3),
                    Valuteringsdatum = new DateTime(2026, 11, 3),
                    Valuta = "SEK", Belopp = 150632, MottagandeKontonummer = "4880886",
                    UrsprungligValuta = "SEK", UrsprungligtBelopp = 150632,
                    EgenReferens = "Inbetalningar Bankgiro", Transaktionskod = "0",
                    Transaktionstext = "Inbetalningar Bankgiro", Bankgironummer = "4880886", Saldo = 1376837.45,Frankontonummer="1930"
                },
                new()
                {
                    ID = 8, Kundnummer = "80005831",
                    Bokforingsdatum = new DateTime(2026, 11, 1),
                    Transaktionsdatum = new DateTime(2026, 11, 1),
                    Valuteringsdatum = new DateTime(2026, 11, 1),
                    Valuta = "SEK", Belopp = -99, MottagandeKontonummer = null,
                    UrsprungligValuta = "SEK", UrsprungligtBelopp = -99,
                    EgenReferens = null, Transaktionskod = "0",
                    Transaktionstext = "Månadsavgift Företagskonto", Bankgironummer = null, Saldo = 1226205.45,Frankontonummer="1930"
                },
                new()
                {
                    ID = 9, Kundnummer = "80005831",
                    Bokforingsdatum = new DateTime(2026, 10, 28),
                    Transaktionsdatum = new DateTime(2026, 10, 28),
                    Valuteringsdatum = new DateTime(2026, 10, 28),
                    Valuta = "SEK", Belopp = -363, MottagandeKontonummer = "54559398",
                    UrsprungligValuta = "SEK", UrsprungligtBelopp = -363,
                    EgenReferens = "erik annmobil", Transaktionskod = "0",
                    Transaktionstext = "erik annmobil", Bankgironummer = "54559398", Saldo = 1226304.45,Frankontonummer="1930"
                },
                new()
                {
                    ID = 10, Kundnummer = "80005831",
                    Bokforingsdatum = new DateTime(2026, 10, 26),
                    Transaktionsdatum = new DateTime(2026, 10, 26),
                    Valuteringsdatum = new DateTime(2026, 10, 26),
                    Valuta = "SEK", Belopp = -7000, MottagandeKontonummer = "6129416515428",
                    UrsprungligValuta = "SEK", UrsprungligtBelopp = -7000,
                    EgenReferens = "månadslön Ann", Transaktionskod = "0",
                    Transaktionstext = "månadslön Ann", Bankgironummer = null, Saldo = 1226667.45,Frankontonummer="1930"
                },
                new()
                {
                    ID = 11, Kundnummer = "80005831",
                    Bokforingsdatum = new DateTime(2026, 10, 25),
                    Transaktionsdatum = new DateTime(2026, 10, 25),
                    Valuteringsdatum = new DateTime(2026, 10, 25),
                    Valuta = "SEK", Belopp = -43000, MottagandeKontonummer = "92351293290",
                    UrsprungligValuta = "SEK", UrsprungligtBelopp = -43000,
                    EgenReferens = "månadslön Erik", Transaktionskod = "0",
                    Transaktionstext = "månadslön Erik", Bankgironummer = null, Saldo = 1233667.45,Frankontonummer="1930"
                },
                new()
                {
                    ID = 12, Kundnummer = "80005831",
                    Bokforingsdatum = new DateTime(2026, 10, 12),
                    Transaktionsdatum = new DateTime(2026, 10, 12),
                    Valuteringsdatum = new DateTime(2026, 10, 12),
                    Valuta = "SEK", Belopp = -41573, MottagandeKontonummer = "50501055",
                    UrsprungligValuta = "SEK", UrsprungligtBelopp = -41573,
                    EgenReferens = "arb g dekl prel skatt", Transaktionskod = "341",
                    Transaktionstext = "arb g dekl prel skatt", Bankgironummer = null, Saldo = 1276667.45,Frankontonummer="1930"
                },
                new()
                {
                    ID = 13, Kundnummer = "80005831",
                    Bokforingsdatum = new DateTime(2026, 10, 5),
                    Transaktionsdatum = new DateTime(2026, 10, 5),
                    Valuteringsdatum = new DateTime(2026, 10, 5),
                    Valuta = "SEK", Belopp = 150632, MottagandeKontonummer = "4880886",
                    UrsprungligValuta = "SEK", UrsprungligtBelopp = 150632,
                    EgenReferens = null, Transaktionskod = "722",
                    Transaktionstext = "0004880886", Bankgironummer = "4880886", Saldo = 1318240.45,Frankontonummer="1930"
                },
                new()
                {
                    ID = 14, Kundnummer = "80005831",
                    Bokforingsdatum = new DateTime(2026, 10, 1),
                    Transaktionsdatum = new DateTime(2026, 10, 1),
                    Valuteringsdatum = new DateTime(2026, 10, 1),
                    Valuta = "SEK", Belopp = -99, MottagandeKontonummer = null,
                    UrsprungligValuta = "SEK", UrsprungligtBelopp = -99,
                    EgenReferens = null, Transaktionskod = "0",
                    Transaktionstext = "Månadsavgift Företagskonto", Bankgironummer = null, Saldo = 1167608.45,Frankontonummer="1930"
                }
            ];
        }

        public static void SeedData(ModelBuilder modelBuilder)
        {
            var items = Population();
            modelBuilder.Entity<Kontoutdrag>().HasData(items);
            Console.WriteLine($"Added {items.Count} {typeof(Kontoutdrag).Name}");
        }
    }
}
