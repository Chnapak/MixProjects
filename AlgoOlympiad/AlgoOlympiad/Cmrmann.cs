using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgoOlympiad
{
    internal class Cmrmann
    {
        public void Run()
        {
            int n = 9;
            string tiles = "XOXXXXXXX";
            int sizes = Convert.ToInt32(Math.Floor(Math.Sqrt((n))));


            int[,] data = new int[sizes-2, 2];

            for (int i = 0; i < tiles.Length - 2; i++)
            {
                for (int j = 0; j < data.GetLength(0); j++) 
                {
                    if (i >= Math.Pow((j + 3), 2))
                    {
                        char removedTile = tiles[i-1];

                        if (removedTile == 'X')
                        {
                            data[j, 0]--;
                        }
                        else
                        {
                            data[j, 1]--;
                        }
                    }

                    if (i <= tiles.Length - Math.Pow((j + 2), 2))
                    {
                        char futureTile = tiles[Convert.ToInt32(i + Math.Pow((j + 2), 2))];

                        if (futureTile == 'X')
                        {
                            data[j, 0]++;
                        }
                        else
                        {
                            data[j, 1]++;
                        }
                    }
                }

            }
        }
    }
}
