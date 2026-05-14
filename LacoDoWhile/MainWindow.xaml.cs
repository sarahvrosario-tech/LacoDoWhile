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

namespace LacoDoWhile;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        tbNumeroEscolhido.Focus();
    }


    private void ComecarSortear(object sender, RoutedEventArgs e)
    {
        string numeroDigitado = tbNumeroEscolhido.Text;
        int numeroDigitadoConvertido = Convert.ToInt32(numeroDigitado);
        try
        {
            numeroDigitadoConvertido = Convert.ToInt32(numeroDigitado);
        }

        catch (FormatException)
        {
            MessageBox.Show(" O caracter digitado nao aceito");
        }
        catch (OverflowException)
        {
            MessageBox.Show("Numero digitado tem que ser entre 0 e 10");
            return;
        }

        if (numeroDigitadoConvertido < 0 || numeroDigitadoConvertido > 10)
        {
            MessageBox.Show("O numero digitado tem que ser entre 0 e 10.", "Erro!");
            return;
        }

        int numeroEscolhidoMaquina;
        var sorteador = new Random();
        int contador = 0;
        do
        {
            numeroEscolhidoMaquina = sorteador.Next(0, 11);
            MessageBox.Show(
                $"o usuario escolheu{numeroDigitadoConvertido} e a maquina escolheu {numeroEscolhidoMaquina}");
            contador++;
        } while (numeroEscolhidoMaquina != numeroDigitadoConvertido);

        MessageBox.Show($"O comuputador sorteou {contador} vezes");
    }

    private void QuandoEnterPressionado(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            ComecarSortear(sender, e);
        }
    }
}