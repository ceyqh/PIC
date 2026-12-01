using PIC.APIClient;
using PIC.Model;
using PIC.Utilities;
using PIC.View;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace PIC.ViewModel
{
    internal class AfegirDispositiuVM: Utilities.ViewModelBase
    {
        private readonly DispositiusApiClient _dispositiusApiClient;
        private readonly CategoriesApiClient _categoriesApiClient;

        private readonly DispositiusVM _dispositiusVM;
        public MissatgeErrorVM MissatgeError { get; set; }

        // Validador per assegurar que no es dupliquen accions
        private bool esPotAfegir = true;

        // CONSTRUCTOR
        public AfegirDispositiuVM(DispositiusVM dispositiusVM)
        {
            _dispositiusVM = dispositiusVM;

            MissatgeError = new MissatgeErrorVM();
            _dispositiusApiClient = new DispositiusApiClient();
            _categoriesApiClient = new CategoriesApiClient();

            CarregarCategories();
        }

        // ID
        private string _id;
        public string Id
        {
            get => _id;
            set
            {
                _id = value;
                OnPropertyChanged();
            }
        }

        // NOM
        private string _nom;
        public string Nom
        {
            get => _nom;
            set
            {
                _nom = value;
                OnPropertyChanged();
            }
        }

        // UBICACIO
        private string _ubicacio;
        public string Ubicacio
        {
            get => _ubicacio;
            set
            {
                _ubicacio = value;
                OnPropertyChanged();
            }
        }

        // SISTEMA OPERATIU
        private string _sistemaOperatiu;
        public string SistemaOperatiu
        {
            get => _sistemaOperatiu;
            set
            {
                _sistemaOperatiu = value;
                OnPropertyChanged();
            }
        }

        // GPU
        private string _gpu;
        public string GPU
        {
            get => _gpu;
            set
            {
                _gpu = value;
                OnPropertyChanged();
            }
        }

        // CPU
        private string _cpu;
        public string CPU
        {
            get => _cpu;
            set
            {
                _cpu = value;
                OnPropertyChanged();
            }
        }

        // RAM
        private string _ram;
        public string RAM
        {
            get => _ram;
            set
            {
                _ram = value;
                OnPropertyChanged();
            }
        }

        // RAM
        private string _detalls;
        public string Detalls
        {
            get => _detalls;
            set
            {
                _detalls = value;
                OnPropertyChanged();
            }
        }

        // VISIBILITAT MENU
        private Visibility _esVisble = Visibility.Collapsed;
        public Visibility EsVisible
        {
            get => _esVisble;
            set
            {
                _esVisble = value;
                OnPropertyChanged();
            }
        }

        // LLISTA CATEGORIES
        private List<Categoria> _categories;
        public List<Categoria> Categories
        {
            get => _categories;
            set
            {
                _categories = value;
                OnPropertyChanged();
            }
        }

        // CATEGORIA SELECCIONAT
        private long _categoriaId;
        public long CategoriaId
        {
            get => _categoriaId;
            set
            {
                _categoriaId = value;
                OnPropertyChanged();
            }
        }

        // CARREGAR CATEGORIES
        private async void CarregarCategories()
        {
            var categories = await _categoriesApiClient.GetAllCategoriesAsync();

            // Si falla la càrrega de categories
            if (categories == null)
            {
                Categories = new List<Categoria>();
            }
            // Si es retornen les categories correctament
            else
            {
                Categories = categories.ToList();
            }

            // Si es retornen buits
            if (Categories == null || Categories.Count < 1)
            {
                MissatgeError.Mostrar("Hi ha hagut un problema al carregar les categories.");
            }
            else
            {
                CategoriaId = Categories[0].Id;
            }
        }

        // OBRIR FINESTRA
        public void Mostrar()
        {
            Id = "";
            Nom = "";
            Ubicacio = "";
            SistemaOperatiu = "";
            RAM = "";
            GPU = "";
            CPU = "";
            Detalls = "";

            esPotAfegir = true;
            EsVisible = Visibility.Visible;
        }

        // TANCAR FINESTRA
        public ICommand TancarFinestra => new RelayCommand(_ =>
        {
            EsVisible = Visibility.Collapsed;
        });

        // AFEGIR NOU DISPOSITIU
        public ICommand AfegirDispositiu_Click => new RelayCommand(async _ =>
        {
            if (!esPotAfegir)
            {
                return;
            }

            esPotAfegir = false;

            // Si hi ha camps buits
            if (string.IsNullOrWhiteSpace(Nom))
            {
                MissatgeError.Mostrar("No hi poden haver camps buits.");
                esPotAfegir = true;
                return;
            }

            // Crear nou dispositiu
            Dispositiu nouDispositiu = new Dispositiu();
            nouDispositiu.IdCategoria = CategoriaId;
            nouDispositiu.Id = Id;
            nouDispositiu.Nom = Nom;
            nouDispositiu.Ubicacio = Ubicacio;
            nouDispositiu.Credencials = "prova";
            nouDispositiu.SistemaOperatiu = SistemaOperatiu;
            nouDispositiu.RAM = RAM;
            nouDispositiu.GPU = GPU;
            nouDispositiu.CPU = CPU;
            nouDispositiu.Detalls= Detalls;
            nouDispositiu.Estat = "Disponible";

            Dispositiu dispositiuCreat = await _dispositiusApiClient.PostDispositiuAsync(nouDispositiu);

            // Si crear el dispositiu falla
            if (dispositiuCreat == null)
            {
                MissatgeError.Mostrar("Hi ha hagut un problema al crear el dispositiu.");
                esPotAfegir = true;
                return;
            }

            await _dispositiusVM.MostrarDispositiusAsync();
            EsVisible = Visibility.Collapsed;
        });
    }
}
