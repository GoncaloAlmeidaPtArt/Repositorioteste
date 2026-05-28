using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace TesteBlackout
{
    public class Score
    {
        public int[] PegaScoresScore(int score)
        {
            string[] scoresteste = new string[4];
            int[] scores = new int[4];
            int x = 0;

            StreamReader sr = new StreamReader("HighScore.txt");

            while((scoresteste[x] = sr.ReadLine()) != null)
            {
                x = x +1;
            }

            sr.Close();

            scores[0] = Convert.ToInt32(scoresteste[0]);
            scores[1] = Convert.ToInt32(scoresteste[1]);
            scores[2] = Convert.ToInt32(scoresteste[2]);

            return scores;
        }

        public int[] ComparaScores(int dificuldade, int scoreAtual, int[] scoreGuardado)
        {
            if(dificuldade == 0)
            {
                if(scoreAtual < scoreGuardado[0])
                {
                    scoreGuardado[0] = scoreAtual;
                }
            }

            if(dificuldade == 1)
            {
                if(scoreAtual < scoreGuardado[1])
                {
                    scoreGuardado[1] = scoreAtual;
                }
            }

            if(dificuldade == 2)
            {
                if(scoreAtual < scoreGuardado[2])
                {
                    scoreGuardado[2] = scoreAtual;
                }
            }

            return scoreGuardado;
        }

        public void MudaScores(int[] scores)
        {
            StreamWriter sw = new StreamWriter("HighScore.txt");

            for(int x = 0; x < 3; x++)
            {
                sw.WriteLine(scores[x]);
            }

            sw.Close();
        }
    }
}