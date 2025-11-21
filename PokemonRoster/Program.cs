using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Xml.Linq;

namespace PokemonRoster
{
    internal class Program
    {
        static void Main(string[] args)
        {
        
            try
            {
                
                Pokemon[] pokemons = new Pokemon[6];
                pokemons[0] = new Pokemon()
                {
                    Name = "Pikachu",
                    Level = 1,
                    Type = "Energy"
                };
                pokemons[1] = new Pokemon();
                pokemons[1].Name = "Bulbasur";
                pokemons[1].Level = 2;
                pokemons[1].Type = "Water";

                pokemons[2] = new Pokemon()
                {
                    Name = "Charmander",
                    Level = 2,
                    Type = "Fire"
                };

                pokemons[3] = new Pokemon()
                {
                    Name = "Squirtle",
                    Level = 4,
                    Type = "Water"
                };

                Pokemon firstPokemon = pokemons[0];
                Console.WriteLine(firstPokemon);
                //Console.WriteLine(pokemons[0]);

                //Verwijder pokemon op index 3
                Array.Clear(pokemons, 3, 1);
                pokemons[3] = null;

                PrintPokemonRoster(pokemons);

                Console.WriteLine("Is lengte 6?" + IsValidPokemonRosterSize(pokemons));

                Pokemon[] pokemonsTwo = new Pokemon[6];
                {
                    new Pokemon() { Name = "Pikachu", Level = 1, Type = "Energy" };
                    new Pokemon() { Name = "Bulbasaur", Level = 2, Type = "Water" };
                    new Pokemon() { Name = "Charmander", Level = 3, Type = "Fire" };

                }

                Pokemon[] pokemons2 = new Pokemon[];

                Trainer trainer1 = new Trainer();
                {

                }



            }
            catch (Exception ex)
            {

                Console.WriteLine(ex.Message);
            }

            
           
            

                    
        }

        //       static void Main(string[] args)
        //        {
        //            string[] pokemons = new string[6];
        //            pokemons[0] = "Pikachu";
        //            pokemons[1] = "Bulbasaur";
        //            pokemons[2] = "Charmander";
        //            pokemons[3] = "Squitrle";



        //            Console.WriteLine(pokemons[0]);

        //            string[] pokemonseconddeck = { "Pikachu", "Bulbasaur", "Charmander", "Squitrle" };
        //            Array.Clear(pokemonseconddeck, 3, 1);

        //            foreach (string pokemon in pokemons)
        //            {
        //                Console.WriteLine($"Lengte is 6? {IsValidPokemonRosterSize(pokemons)}");

        //                string[] secondRoster = { "Eevee", "Lopunny" };
        //            }

        static void PrintPokemonRoster(Pokemon[] pokemons)
        {
            for (int i = 0; i < pokemons.Length; i++)
            {
                Console.WriteLine(pokemons[i]);
            }
        }

        static bool IsValidPokemonRosterSize(Pokemon[] pokemons)
                    {
                        if(pokemons.Length == 6)
                        {
                            return pokemons.Length == 6;
                            {
                                return true;
                            }
                        }
                        else
                        {
                            return false;
                        }
                    }






        //        }
    }
}
