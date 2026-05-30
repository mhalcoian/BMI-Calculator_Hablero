using BMI_Calculator_Hablero.MVVM.Views;

namespace BMI_Calculator_Hablero
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new ViewPage();
        }
    }
}
