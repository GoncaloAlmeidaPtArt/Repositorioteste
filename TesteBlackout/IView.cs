using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Blackout
{
    public interface IView
    {
        
        //Mostrar o tabuleiro
        public void ShowCellsGrid(Cells[,] board);
    }
}