
using CommunityToolkit.Maui.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace FaceRecognizer.ViewModels;

public partial class DiemDanhViewModel : ObservableObject
{
    private readonly IServiceProvider _serviceProvider;
    private Popup? _currentpopup;
    public bool isStop = false;
    public DiemDanhViewModel(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public void setCurrentpopup(Popup popup)
    {
        _currentpopup = popup;
    }
    [RelayCommand]
    public async Task ClosePopup()
    {
        isStop = true;
        if (_currentpopup != null)
            _currentpopup.Close();
    }

}
