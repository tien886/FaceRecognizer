using FaceRecognizer.ViewModels;

namespace FaceRecognizer.Views;

public partial class ManHinhChoView : ContentPage
{
	public ManHinhChoView(ManHinhChoViewModel vm)
	{
		InitializeComponent();
        BindingContext = vm;
	}
}