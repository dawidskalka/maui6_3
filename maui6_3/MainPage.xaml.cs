using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace maui6_3;

public partial class MainPage : ContentPage, INotifyPropertyChanged
{
    private string _tekst = "";
    private const int MaxLimit = 100;

    public string Tekst
    {
        get => _tekst;
        set
        {
            if (_tekst != value)
            {
                _tekst = value;

                OnPropertyChanged();

                OnPropertyChanged(nameof(LiczbaZnakow));
                OnPropertyChanged(nameof(PozostaloZnakow));
                OnPropertyChanged(nameof(CzyPrzekroczonoLimit));
            }
        }
    }

    public int LiczbaZnakow => Tekst?.Length ?? 0;

    public int PozostaloZnakow => Math.Max(0, MaxLimit - LiczbaZnakow);

    public bool CzyPrzekroczonoLimit => LiczbaZnakow > MaxLimit;

    public MainPage()
    {
        InitializeComponent();

        this.BindingContext = this;
    }


    public event PropertyChangedEventHandler PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}