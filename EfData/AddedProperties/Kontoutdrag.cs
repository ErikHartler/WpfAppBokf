using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.EntityFrameworkCore.Query;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace EfData.Models
{
    public partial class Kontoutdrag

    {
        //ID Kundnummer Frånkontonummer Landskod    Bokföringsdatum Referens    Transaktionsdatum Valuteringsdatum      Valuta Belopp  Tecken belopp   Mottagande kontonummer  Ursprunglig valuta  Ursprungligt belopp Egen referens ID Egen referens           Transaktionskod Händelsetext    Transaktionskodtext Transaktionstext Bankgironummer  Saldo      Tecken saldo
        //1	 80005831			                    2026-11-27		            2026-11-27	      2026-11-27	        SEK	-360		                54559398	            SEK	                -360		                        ann erik mobil	        0			    ann erik mobil	                                        54559398	1286539,95	
        //2	 80005831			                    2026-11-26		            2026-11-26	      2026-11-26	        SEK	84730,5		                4880886	                SEK	                84730,5		                        Inbetalningar Bankgiro  0               Inbetalningar Bankgiro                                  4880886	    1286899,95	
        //3	 80005831			                    2026-11-25		            2026-11-25	      2026-11-25	        SEK	-7000		                6129416515428	        SEK	                -7000		                        månadslön Ann           0               månadslön Ann                                                       1202169,45	
        //4	 80005831			                    2026-11-25		            2026-11-25	      2026-11-25	        SEK	-43000		                92351293290	            SEK	                -43000		                        månadslön Erik          0               månadslön Erik                                                      1209169,45	
        //5	 80005831			                    2026-11-12		            2026-11-12	      2026-11-12	        SEK	-83095		                50501055	            SEK	                -83095		                        momsdekl Juli -September 2026	0	    momsdekl Juli -September 2026	                        50501055	1252169,45	
        //6	 80005831						        2026-11-12		            2026-11-12	      2026-11-12	        SEK	-41573		                50501055	            SEK	                -41573		                        arb g dekl + deb prel skatt 0           arb g dekl + deb prel skatt                             50501055	1335264,45	
        //7	 80005831						        2026-11-03		            2026-11-03	      2026-11-03	        SEK	150632		                4880886	                SEK	                150632		                        Inbetalningar Bankgiro  0               Inbetalningar Bankgiro                                  4880886	    1376837,45	
        //8	 80005831						        2026-11-01		            2026-11-01	      2026-11-01	        SEK	-99			                                        SEK	                -99			                                                0			    Månadsavgift Företagskonto                                          1226205,45	
        //9	 80005831						        2026-10-28		            2026-10-28	      2026-10-28	        SEK	-363		                54559398	            SEK	                -363		                        erik annmobil           0               erik annmobil                                           54559398	1226304,45	
        //10 80005831						        2026-10-26		            2026-10-26	      2026-10-26	        SEK	-7000		                6129416515428	        SEK	                -7000		                        månadslön Ann           0               månadslön Ann                                                       1202169,45	


        private static int seedKundnummer = 80005831;
        private static List<Tuple<int, object?[]>> ValueStorage { get; } = [

            Tuple.Create(seedKundnummer, new object?[] 
            { 
                null, null, DateTime.Parse("2026-11-27"), null, DateTime.Parse("2026-11-27"),   DateTime.Parse("2026-11-27"), "SEK", -360,null, null, "SEK", -360, null, null, "ann erik mobil", 0, "ann erik mobil", null, null, "54559398", 1286539.95
            }),
            Tuple.Create(seedKundnummer, new object?[] 
            { 
                null, null, DateTime.Parse("2026-11-26"), null, DateTime.Parse("2026-11-26") ,  DateTime.Parse("2026-11-27"), "SEK",84730.5,null, null, "SEK", 84730.5, null, null, "ann erik mobil", 0, "ann erik mobil", null, null, "54559398", 1371270.45
            }),
            Tuple.Create(seedKundnummer, new object?[] 
            { 
                null, null, DateTime.Parse("2026-11-25"), null, DateTime.Parse("2026-11-25") ,  DateTime.Parse("2026-11-27"), "SEK",-7000,null, null, "SEK", -7000, null, null, "ann erik mobil", 0, "ann erik mobil", null, null, "54559398", 1364270.45
            }),
            Tuple.Create(seedKundnummer, new object?[] 
            { 
                null, null, DateTime.Parse("2026-11-25"), null, DateTime.Parse("2026-11-25") ,  DateTime.Parse("2026-11-27"), "SEK",-43000,null, null, "SEK", -43000, null, null, "ann erik mobil", 0, "ann erik mobil", null, null, "54559398", 1321270.45
            }),
         ];
        public static void SeedData(ModelBuilder modelBuilder)
        {
            var betalsatt = new List<Kontoutdrag>();
            foreach (var role in ValueStorage.ToList())
            {
                var item = new Kontoutdrag {
                    //Kundnummer Frånkontonummer Landskod    Bokföringsdatum Referens    Transaktionsdatum Valuteringsdatum
                    //Valuta Belopp  Tecken belopp   Mottagande kontonummer  Ursprunglig valuta  Ursprungligt belopp Egen referens ID Egen referens
                    //Transaktionskod Händelsetext    Transaktionskodtext Transaktionstext Bankgironummer  Saldo      Tecken saldo
                    Kundnummer = role.Item1.ToString(),
                    Frankontonummer = role.Item2[0]?.ToString(),
                    Landskod = role.Item2[1]?.ToString(),
                    Bokforingsdatum = DateTime.Parse(role.Item2[2]?.ToString() ?? string.Empty),
                    Referens =   role.Item2[3]?.ToString(),
                    Transaktionsdatum = DateTime.Parse(role.Item2[4]?.ToString() ?? string.Empty),
                    Valuteringsdatum = DateTime.Parse(role.Item2[5]?.ToString() ?? string.Empty),
                    Valuta = role.Item2[6]?.ToString(),
                    Belopp = role.Item2[7] as double?,
                    TeckenBelopp = role.Item2[8]?.ToString(),
                    MottagandeKontonummer = role.Item2[9]?.ToString(),
                    UrsprungligValuta = role.Item2[10]?.ToString(),
                    UrsprungligtBelopp = role.Item2[11] as double?,
                    EgenReferensID = role.Item2[12]?.ToString(),
                    EgenReferens = role.Item2[13]?.ToString(),
                    Transaktionskod = role.Item2[14]?.ToString(),
                    Handelsetext = role.Item2[15]?.ToString(),
                    Transaktionskodtext = role.Item2[16]?.ToString(),
                    Transaktionstext = role.Item2[17]?.ToString(),
                    Bankgironummer = role.Item2[18]?.ToString(),
                    Saldo = role.Item2[19] as double?,
                    TeckenSaldo = role.Item2[20]?.ToString(),
                    
                };
                betalsatt.Add(item);
            }
            modelBuilder.Entity<Kontoutdrag>().HasData(betalsatt);
            Console.WriteLine($"Added {betalsatt.Count} {typeof(Kontoutdrag).Name}");
        }
    }
}
