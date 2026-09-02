using Rappel_projets_speciaux.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Rappel_projets_speciaux.Commands;
using Rappel_projets_speciaux.Models;
using System.Collections.ObjectModel;

namespace Rappel_projets_speciaux.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        NhlDataImporter NhlData = new NhlDataImporter();

        ObservableCollection<Team> TeamList = new ObservableCollection<Team> { };

        public MainViewModel()
        {

        }
    }
}
