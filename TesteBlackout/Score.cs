using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace TesteBlackout
{
    public class Score
    {
        /// <summary>
        /// pega os valores que estão no ficheiro de highscore
        /// </summary>
        /// <param name="score"></param>
        /// <returns></returns>
        public int[] PegaScoresScore()
        {
            //Criação das variaveis de apoio, que recebem os highscores
            string[] scoresteste = new string[4];
            int[] scores = new int[4];
            int x = 0;

            //Abre o ficheiro
            StreamReader sr = new StreamReader("HighScore.txt");

            //Pega os documentos do ficheiro até o ficheiro terminar
            while((scoresteste[x] = sr.ReadLine()) != null)
            {
                x = x +1;
            }

            //Fecha o ficheiro
            sr.Close();

            //Recebe cada um dos 3 highscores
            scores[0] = Convert.ToInt32(scoresteste[0]);
            scores[1] = Convert.ToInt32(scoresteste[1]);
            scores[2] = Convert.ToInt32(scoresteste[2]);

            //Retorna o highscore
            return scores;
        }

        /// <summary>
        /// Metodo para comparar os highscores com o highscore atual
        /// </summary>
        /// <param name="dificuldade"></param>
        /// <param name="scoreAtual"></param>
        /// <param name="scoreGuardado"></param>
        /// <returns></returns>
        public int[] ComparaScores(int dificuldade, int scoreAtual, int[] scoreGuardado)
        {
            //Verifica se o highscore atual é menor, se or altera
            if(dificuldade == 0)
            {
                if(scoreAtual < scoreGuardado[0])
                {
                    scoreGuardado[0] = scoreAtual;
                }
            }

            //Verifica se o highscore atual é menor, se or altera
            if(dificuldade == 1)
            {
                if(scoreAtual < scoreGuardado[1])
                {
                    scoreGuardado[1] = scoreAtual;
                }
            }

            //Verifica se o highscore atual é menor, se or altera
            if(dificuldade == 2)
            {
                if(scoreAtual < scoreGuardado[2])
                {
                    scoreGuardado[2] = scoreAtual;
                }
            }

            return scoreGuardado;
        }

        /// <summary>
        /// Muda os highscores no proprio ficheiro, para guardar entre seções
        /// </summary>
        /// <param name="scores"></param>
        public void MudaScores(int[] scores)
        {
            //Abre o ficheiro
            StreamWriter sw = new StreamWriter("HighScore.txt");

            //Escreve os novos highscores
            for(int x = 0; x < 3; x++)
            {
                sw.WriteLine(scores[x]);
            }

            //Fecha o ficheiro
            sw.Close();
        }
    }
}