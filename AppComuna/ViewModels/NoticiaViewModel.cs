using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace AppComuna.ViewModels
{
    public class NoticiaViewModel : INotifyPropertyChanged
    {
        private int _noticiaID;
        private string _titulo;
        private string _contenido;
        private DateTime _fechaPublicacion;
        private int _publicadoPor;
        private string _imagenUrl;

        public int NoticiaID
        {
            get => _noticiaID;
            set { _noticiaID = value; OnPropertyChanged(); }
        }

        public string Titulo
        {
            get => _titulo;
            set { _titulo = value; OnPropertyChanged(); }
        }

        public string Contenido
        {
            get => _contenido;
            set { _contenido = value; OnPropertyChanged(); }
        }

        public DateTime FechaPublicacion
        {
            get => _fechaPublicacion;
            set { _fechaPublicacion = value; OnPropertyChanged(); }
        }

        public int PublicadoPor
        {
            get => _publicadoPor;
            set { _publicadoPor = value; OnPropertyChanged(); }
        }

        public string ImagenUrl
        {
            get => _imagenUrl;
            set { _imagenUrl = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}