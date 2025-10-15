namespace MauiApp4;

public partial class StandardCalculatorPage : ContentPage
{
    string currentEntry = "";  // Kullanýcýnýn girdiði sayý ve iþlem
    string operatorSymbol = "";  // Kullanýcýnýn seçtiði iþlem
    double firstNumber;  // Ýlk girilen sayý

    public StandardCalculatorPage()
    {
        InitializeComponent();
    }

    // Sayý tuþuna basýldýðýnda çalýþacak fonksiyon
    void OnNumberClicked(object sender, EventArgs e)
    {
        var button = (Button)sender;
        currentEntry += button.Text;  // Sayýyý mevcut iþleme ekle
        OperationLabel.Text = currentEntry;  // Ýþlem adýmýný üstteki Label'e ekle
    }

    // Ýþlem tuþuna basýldýðýnda çalýþacak fonksiyon
    void OnOperatorClicked(object sender, EventArgs e)
    {
        var button = (Button)sender;

        // Ýlk sayýyý aldýktan sonra operatörü ve sayýyý label'e ekle
        if (double.TryParse(currentEntry, out firstNumber))
        {
            operatorSymbol = button.Text;  // Operatörü al
            currentEntry += " " + operatorSymbol + " ";  // Operatörü ekle
        }

        OperationLabel.Text = currentEntry;  // Ýþlem adýmlarýný göster
    }

    // Hesaplama tuþuna basýldýðýnda çalýþacak fonksiyon
    void OnCalculateClicked(object sender, EventArgs e)
    {
        // Bu sefer daha güvenli bir þekilde sayýlarý ve iþlemi kontrol edelim
        var parts = currentEntry.Split(' ');  // Ýki sayý ve bir iþlem arasýnda boþlukla ayýrýyoruz.

        if (parts.Length == 3 && double.TryParse(parts[0], out firstNumber) && double.TryParse(parts[2], out double secondNumber))
        {
            try
            {
                // Operatöre göre iþlemi yapýyoruz
                double result = operatorSymbol switch
                {
                    "+" => firstNumber + secondNumber,  // Toplama
                    "-" => firstNumber - secondNumber,  // Çýkarma
                    "x" => firstNumber * secondNumber,  // Çarpma
                    "÷" => secondNumber == 0 ? throw new DivideByZeroException() : firstNumber / secondNumber,  // Bölme
                    _ => 0  // Geçersiz iþlem
                };

                ResultLabel.Text = $"{result}";  // Sonucu göster
                currentEntry = result.ToString();  // Yeni iþlem için güncelle
            }
            catch (DivideByZeroException)
            {
                ResultLabel.Text = "Hata: 0'a bölünemez!";  // Bölme hatasý
                currentEntry = "";
            }
        }
        else
        {
            ResultLabel.Text = "Hata: Geçersiz giriþ!";  // Geçersiz giriþ hatasý
        }
    }

    // Temizleme tuþuna basýldýðýnda çalýþacak fonksiyon
    void OnClearClicked(object sender, EventArgs e)
    {
        currentEntry = "";
        firstNumber = 0;
        operatorSymbol = "";
        OperationLabel.Text = "";
        ResultLabel.Text = "";
    }

    // Sadece giriþ kýsmýný temizlemek için kullanýlan fonksiyon
    void OnClearEntryClicked(object sender, EventArgs e)
    {
        currentEntry = "";
        OperationLabel.Text = "";
    }

    // Kare alma tuþuna basýldýðýnda çalýþacak fonksiyon
    void OnSquareClicked(object sender, EventArgs e)
    {
        if (double.TryParse(currentEntry, out double number))
        {
            currentEntry = (number * number).ToString();  // Sayýnýn karesini al
            ResultLabel.Text = currentEntry;
        }
    }

    // Tersini alma tuþuna basýldýðýnda çalýþacak fonksiyon
    void OnInverseClicked(object sender, EventArgs e)
    {
        if (double.TryParse(currentEntry, out double number) && number != 0)
        {
            currentEntry = (1 / number).ToString();  // Sayýnýn tersini al
            ResultLabel.Text = currentEntry;
        }
        else
        {
            ResultLabel.Text = "Hata: 0'a bölünemez!";  // 0'a bölme hatasý
        }
    }

    // Karekök alma tuþuna basýldýðýnda çalýþacak fonksiyon
    void OnSqrtClicked(object sender, EventArgs e)
    {
        if (double.TryParse(currentEntry, out double number) && number >= 0)
        {
            currentEntry = Math.Sqrt(number).ToString();  // Sayýnýn karekökünü al
            ResultLabel.Text = currentEntry;
        }
        else
        {
            ResultLabel.Text = "Hata: Geçersiz sayý!";  // Geçersiz sayý hatasý
        }
    }

    // Sayýnýn negatifini alma tuþuna basýldýðýnda çalýþacak fonksiyon
    void OnPlusMinusClicked(object sender, EventArgs e)
    {
        if (double.TryParse(currentEntry, out double number))
        {
            currentEntry = (-number).ToString();  // Sayýnýn negatifini al
            ResultLabel.Text = currentEntry;
        }
    }

    // Yüzde tuþuna basýldýðýnda çalýþacak fonksiyon
    void OnPercentageClicked(object sender, EventArgs e)
    {
        if (double.TryParse(currentEntry, out double number))
        {
            currentEntry = (number / 100).ToString();  // Sayýyý yüzdeye çevir
            ResultLabel.Text = currentEntry;
        }
    }

    // Son karakteri silme tuþuna basýldýðýnda çalýþacak fonksiyon
    void OnDeleteClicked(object sender, EventArgs e)
    {
        if (currentEntry.Length > 0)
        {
            currentEntry = currentEntry.Substring(0, currentEntry.Length - 1);  // Son karakteri sil
            OperationLabel.Text = currentEntry;  // Yeni durumu göster
        }
    }

    // Virgül tuþuna basýldýðýnda çalýþacak fonksiyon
    void OnCommaClicked(object sender, EventArgs e)
    {
        if (!currentEntry.Contains(","))
        {
            currentEntry += ",";  // Virgül ekle
            ResultLabel.Text = currentEntry;
        }
    }
}
