using BMI_Calculator_Hablero.MVVM.Model;

namespace BMI_Calculator_Hablero.MVVM.Views;

public partial class ViewPage : ContentPage
{   
    public ViewPage()
    {
        InitializeComponent();
        BindingContext = new ViewModel();
    }
}