using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace _1WorkISRPO
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private double[,] matrix;
        private int n;

        public MainWindow()
        {
            InitializeComponent();
            
        }

       

       

       

        private void GenerateButton_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(SizeTextBox.Text, out n) && n > 0)
            {
                matrix = new double[n, n];
                Random random = new Random();
                for(int i = 0; i < n; i++)
                {
                    for(int j = 0; j < n; j++)
                    {
                        matrix[i, j] = random.Next(-10, 10);
                    }
                }
                OriginalDataGrid.ItemsSource = VisualArray.ToDataTableTwo(matrix).DefaultView;

            }
            else
            {
                MessageBox.Show("Введите корректный размер матрицы (целое положительное число)","Ошибка",MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        
        private void SwapByRowsButton_Click(object sender, RoutedEventArgs e)
        {
            
            if (matrix != null)
            {
                double[,] swappedMatrix = SwapDiagonalsByRows(matrix);
                ResultDataGrid.ItemsSource = VisualArray.ToDataTableTwo(swappedMatrix).DefaultView;
                SwapByRowsButton.Background = Brushes.LightGreen;
                SwapByRowsButton.FontWeight = FontWeights.Bold;
                SwapByColumnsButton.ClearValue(Button.BackgroundProperty);
                SwapByColumnsButton.ClearValue(Button.FontWeightProperty);
            }

            else
            {
                MessageBox.Show("Создайте матрицу", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }

        }
        private double[,] SwapDiagonalsByRows(double[,] originalMatrix)
        {
            double[,] resultMatrix = (double[,])matrix.Clone();

            for (int i = 0; i < n; i++)
            {
                
                double temp = resultMatrix[i, i];
                resultMatrix[i, i] = resultMatrix[i, n - 1 - i];
                resultMatrix[i, n - 1 - i] = temp;
            }
            return resultMatrix;
        }



        private void SwapByColumnsButton_Click(object sender, RoutedEventArgs e)
        {
            if (matrix != null)
            {
                double[,] swappedMatrix = SwapDiagonalsByColumns(matrix);
                ResultDataGrid.ItemsSource = VisualArray.ToDataTableTwo(swappedMatrix).DefaultView;
                SwapByColumnsButton.Background = Brushes.LightGreen;
                SwapByColumnsButton.FontWeight = FontWeights.Bold;
                SwapByRowsButton.ClearValue(Button.BackgroundProperty);
                SwapByRowsButton.ClearValue(Button.FontWeightProperty);
            }
            else
            {
                MessageBox.Show("Создайте матрицу", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }


        }
        private double[,] SwapDiagonalsByColumns(double[,] originalMatrix)
        {
            double[,] resultMatrix = (double[,])matrix.Clone();

            for (int j = 0; j < n; j++)
            {
                
                double temp = resultMatrix[j, j];
                resultMatrix[j, j] = resultMatrix[n - 1 - j, j];
                resultMatrix[n - 1 - j, j] = temp;
            }
            return resultMatrix;
        }




        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}