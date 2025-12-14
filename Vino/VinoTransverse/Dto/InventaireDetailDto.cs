using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using VinoModel.Entities;

namespace VinoTransverse.Dto
{
    public class InventaireDetailDto : INotifyPropertyChanged
    {
        private int _quantiteApres;

        public int Id { get; set; }
        public int QuantiteAvant { get; set; }
        
        public int QuantiteApres
        {
            get => _quantiteApres;
            set
            {
                if (_quantiteApres != value)
                {
                    _quantiteApres = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(Ecart));

                }
            }
        }

        public int Ecart => QuantiteApres - QuantiteAvant;

        public ArticleDto? Article { get; set; }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
