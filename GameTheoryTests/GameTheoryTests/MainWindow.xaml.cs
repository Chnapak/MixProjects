using System;
using System.Linq;
using System.Windows;
using GameTheoryTests;
using ScottPlot;
using ScottPlot.WPF;
using static GameTheoryTests.CommonGoodsGame;

namespace GameTheoryTests
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            var app = new CommonGoodsGame(5, 10, 10, 1.5);
            app.Run();
        }
    }

    // Extension for ScottPlot to plot the data

    public class CommonGoodsGame : Game
    {
        public double coeficient;
        private double[] profitData;
        private int[] roundsData;

        public CommonGoodsGame(int playerAmount, int roundsAmount, int creditsPerPlayer, double coeficient) : base(playerAmount, roundsAmount, creditsPerPlayer)
        {
            this.coeficient = coeficient;
            profitData = new double[roundsAmount];
            roundsData = new int[roundsAmount];

            // Initialize roundsData
            for (int i = 0; i < roundsData.Length; i++)
            {
                roundsData[i] = i + 1;
            }
        }

        public void Run()
        {
            var random = new Random();
            double[] bankData = new double[rounds];
            double[] profitData = new double[rounds];
            int[] roundsData = new int[rounds];

            for (int i = 0; i < roundsData.Length; i++)
            {
                roundsData[i] = i + 1;
            }

            for (int i = 0; i < this.rounds; i++)
            {
                double collectiveBank = 0;

                string inputs = String.Empty;

                foreach (var player in this.players)
                {
                    // For now it's random

                    int bet = random.Next(Convert.ToInt32(Math.Floor(player.score) + 1));
                    player.betsData[i] = bet;
                    collectiveBank += bet;
                    player.score -= bet;

                    inputs += bet + "; ";
                }

                bankData[i] = collectiveBank;

                Console.WriteLine(inputs);
                double sharedProfit = collectiveBank / this.players.Length;
                profitData[i] = sharedProfit;

                foreach (var player in this.players)
                {
                    player.score += sharedProfit;
                }
            }

            ScottPlot.Plot profitPlot = new();
            profitPlot.Add.Scatter(roundsData, profitData);

            profitPlot.SavePng("profitplot.png", 1000, 1000);
            ScottPlot.Plot wealth = new();

            foreach (Player player in players)
            {
                wealth.Add.Scatter(roundsData, player.betsData);
            }

            profitPlot.SavePng("wealthplot.png", 1000, 1000);
        }

        public class Game
        {
            public Player[] players;
            public int rounds;

            // Konzervativní
            // Riskatntní
            // Náhodný
            // + Strašpytel
            // + Klidný (bez změn)
            // + Zoufalý 

            public Game(int playerAmount, int roundsAmount, int creditsPerPlayer)
            {
                players = new Player[playerAmount];
                rounds = roundsAmount;

                for (int i = 0; i < players.Length; i++)
                {
                    players[i] = new Player(i, creditsPerPlayer, rounds);
                }
            }
            public Game(int playerAmount, int roundsAmount)
            {
                players = new Player[playerAmount];
                rounds = roundsAmount;

                int credits = (playerAmount - 1) * 100;

                for (int i = 0; i < players.Length; i++)
                {
                    players[i] = new Player(i, credits, rounds);
                }
            }
        }

        public class Player
        {
            public int id { get; set; }
            public double score { get; set; }
            public char? strategy { get; set; }
            public int[] betsData { get; set; }
            public Player(int id, int score, char strategy, int rounds)
            {
                this.id = id;
                this.score = score;
                this.strategy = strategy;
                betsData = new int[rounds];
            }
            public Player(int id, int score, int rounds)
            {
                this.id = id;
                this.score = score;
                this.strategy = null;
                betsData = new int[rounds];
            }
        }
    }
}
