using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    public partial class Konto
    {

        private static List<Tuple<int, object[]>> ValueStorage { get; } = [

        Tuple.Create(1221, new object[] {"Inventarier", 0,0,true, "",1}),
        Tuple.Create(1229, new object[] {"Ackumulerade avskrivningar på inventarier och verktyg", 0,0, true, "",1}),
        Tuple.Create(1510, new object[] {"Kundfordringar", 155803.2775,0,true, "",1}),
        Tuple.Create(1630, new object[] {"Skatter", 309498.5925,0, true, "",1}),
        Tuple.Create(1631, new object[] {"Prel f-Skatt företaget", 0,0, true, "",1}),
        Tuple.Create(1610, new object[] {"Kortfristiga fordringar hos Erik", 0,0, true, "",1}),
        Tuple.Create(1790, new object[] {"Upplupna intäkter/förutbetalda konstnader", 0,0, true, "",1}),
        Tuple.Create(1930, new object[] {"Bank Marginalen", 1152799.67,0,true, "",1}),
        Tuple.Create(1931, new object[] {"Bank Collector", 1400125.89,0,true, "",1}),

        Tuple.Create(2081, new object[] {"Aktiekapital", 0,0,false, "",2}),
        Tuple.Create(2940, new object[] {"Arb givaravgifter", 0,0,false, "",2}),
        Tuple.Create(2518, new object[] {"Betald F-skatt", 131660.2175,0,false, "",2}),
        Tuple.Create(2710, new object[] {"Personalskatt", 0,61441.95,false, "",2}),
        Tuple.Create(2650, new object[] {"Redovisningskonto för moms", 0,251280.2675,false, "",2}),
        Tuple.Create(2820, new object[] {"Kortfristiga skulder till Erik", 0,8579.0,false, "",2}),
        Tuple.Create(2821, new object[] {"Kortfristiga skulder till Ann", 0,3465.0,false, "",2}),
        Tuple.Create(2099, new object[] {"Årets resultat", 0,0,false, "",2}),
        Tuple.Create(2898, new object[] {"Outtagen vinstutdelning", 0,0,false, "",2}),
        Tuple.Create(2641, new object[] {"Ingående moms", 0,0,false, "",2}),
        Tuple.Create(2611, new object[] {"Utgående moms", 0,0,false, "",2}),
        Tuple.Create(2512, new object[] {"Beräknad inkomstskatt", 0,0,false, "",2}),
        Tuple.Create(2431, new object[] {"Pågående arb fakturering", 0,0,false, "",2}),
        Tuple.Create(2086, new object[] {"Reservfond", 0,0,false, "",2}),
        Tuple.Create(2017, new object[] {"Årets kapitaltillskott", 0,0,false, "",2}),
        Tuple.Create(2440, new object[] {"Leverantörsskuld", 0,0,false, "",2}),
        Tuple.Create(2731, new object[] {"Avräkning lagstadgade sociala avgifter", 0,0,false, "",2}),
        Tuple.Create(2091, new object[] {"Balanserad V/F", 0,0,false, "",2}),

        Tuple.Create(3001, new object[] {"Försäljning inom Sverige, 25 % moms", 0,0,true, "",3}),
        Tuple.Create(3740, new object[] {"Öres- och kronutjämning", 0,0, true, "",3}),
        Tuple.Create(3004, new object[] {"Försäljning utanför EU (momsfri)", 0,0, true, "",3}),
        Tuple.Create(3960, new object[] {"Valutakursvinster på fordringar och skulder av rörelsekaraktär", 0,0, true, "",3}),

        Tuple.Create(4110, new object[] {"Inköp matriel", 0,0,false, "",4}),

        Tuple.Create(6991, new object[] {"Övriga externa kostnader, avdragsgilla", 0,0,false, "",4}),
        Tuple.Create(6992, new object[] {"Övriga externa kostnader, ej avdragsgilla", 0,0,false, "",4}),
        Tuple.Create(6250, new object[] {"Postbefordran", 0,0,false, "",4}),
        Tuple.Create(7960, new object[] {"Valutakursförluster på fordringar och skulder av rörelsekaraktär", 0,0,false, "",4}),
        Tuple.Create(6020, new object[] {"Egna facktidskrifter", 0,0,false, "",4}),
        Tuple.Create(6071, new object[] {"Representation, avdragsgill", 0,0,false, "",4}),
        Tuple.Create(6072, new object[] {"Representation, ej avdragsgill", 0,0,false, "",4}),
        Tuple.Create(6212, new object[] {"Mobiltelefoni", 0,0,false, "",4}),
        Tuple.Create(6310, new object[] {"Företagsförsäkringar", 0,0,false, "",4}),

        Tuple.Create(7011, new object[] {"Löner", 0,0,false,  "",4}),
        Tuple.Create(7529, new object[] {"Arbetsgivaravgifter för semester- och löneskulder (nya pensionssystemet)", 0,0,false, "",4}),
        Tuple.Create(7521, new object[] {"Arbetsgivaravgifter för löner och ersättningar (nya pensionssystemet)", 0,0,false, "",4}),
        Tuple.Create(7389, new object[] {"Övriga kostnader för förmåner  anställda", 0,0,false, "",4}),
        Tuple.Create(7333, new object[] {" Ersättning för trängselskatt, skattefri", 0,0,false, "",4}),
        Tuple.Create(7331, new object[] {"Skattefria bilersättningar", 0,0,false, "",4}),
        Tuple.Create(7310, new object[] {"Kontanta extraersättningar", 0,0,false, "",4}),
        Tuple.Create(7286, new object[] {"Semesterlöner till företagsledare", 0,0,false, "",4}),
        Tuple.Create(7214, new object[] {"Löner till tjänstemän (nya pensionssystemet) Ann", 0,0,false, "",4}),
        Tuple.Create(7224, new object[] {"Löner till företagsledare (nya pensionssystemet) Erik", 0,0,false, "",4}),
        Tuple.Create(7570, new object[] {"Premier för arbetsmarknadsförsäkringar", 0,0,false, "",4}),

        Tuple.Create(6421, new object[] {"Revision", 0,0,false, "",4}),
        Tuple.Create(5011, new object[] {"Hyra för kontorslokaler", 0,0,false, "",4}),
        Tuple.Create(6110, new object[] {"Kontorsmateriel", 0,0,false, "",4}),
        Tuple.Create(8311, new object[] {"Ränteintäkter från bank", 0,0,false, "",4}),
        Tuple.Create(6570, new object[] {"Bankkostnader", 0,0,false, "",4}),
        Tuple.Create(8910, new object[] {"Skatt som belastar årets resultat", 0,0,false, "",4}),

         ];
        public static void SeedData(ModelBuilder modelBuilder)
        {
            var betalsatt = new List<Konto>();
            foreach (var role in ValueStorage.ToList())
            {
                var valueToAdd = new Konto { 
                    Kontonummer = role.Item1.ToString(), 
                    Benamning = role.Item2[0]?.ToString(), 
                    
                    IbDebetKr = Convert.ToDecimal(role.Item2[1]), 
                    IbKreditKr = Convert.ToDecimal(role.Item2[2]), 
                    OmDebet = Convert.ToBoolean(role.Item2[3]), 
                    Skattekonto = role.Item2[4]?.ToString(),
                    Kontoklass = Convert.ToInt32(role.Item2[5])
                };
                betalsatt.Add(valueToAdd);
            }
            modelBuilder.Entity<Konto>().HasData(betalsatt);
            Console.WriteLine($"Added {betalsatt.Count} {typeof(Konto).Name}");
        }
    }
}
