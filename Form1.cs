using api_exerice.Classes;

namespace API_Onepiece;

public partial class Form1 : Form
{
    private readonly OnePieceServices;

        private async void btnSearch_Click(object sender, EventArgs e)
    {
        try
        {
            btnSearch.Enabled = false;

            string city = citiesList.SelectedText;
            if (string.IsNullOrWhiteSpace(city))
                throw new Exception("Veuillez sélectionner un personnage.");


            OnePieceResponse character = await _character.GetOnepieceCharacterAsync(city);

            lblNameR.Text = character.Name;
            lbl

            }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Erreur",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            btnSearch.Enabled = true;
        }
    }
}

