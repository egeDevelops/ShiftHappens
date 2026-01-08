using System.Text;
using System.Windows;
using System.Windows.Input;

namespace ShiftHappens
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private GlobalKeyboardHook _hook;
        private StringBuilder _wordBuffer = new StringBuilder();

        public MainWindow()
        {
            InitializeComponent();

            // Initialize the hook when the app starts
            _hook = new GlobalKeyboardHook();
            System.Diagnostics.Debug.WriteLine("Hook Initialized!");

            // Clean up when the app closes (Crucial for stability!)
            this.Closed += (s, e) => _hook.Dispose();
        }


    }
}