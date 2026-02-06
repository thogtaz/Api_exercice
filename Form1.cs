using api_exercice.Classes;

namespace api_exercice
{
    public partial class Form1 : Form
    {
        private readonly OnePieceServices _onePieceService;

        public Form1()
        {
            InitializeComponent();
            _onePieceService = new OnePieceServices();

            btnSearch.Click += btnSearch_Click;

            InitializeCharactersList();
        }

        private void InitializeCharactersList()
        //Idéalement, j'aurai souhaité récupérer la liste des personnages directement depuis l'API,
        // mais je ne savais pas le faire seul dans j'ai préféré faire une liste statique pour les tests et la démonstration.
        //J'aimerai aussi par la suite ajouter des filtres de recherche.
        {
            CBName.Items.AddRange(new string[]
             {
                "Ace",
                "Akainu",
                "Aokiji",
                "Arlong",
                "Baggy",
                "Barbe Blanche",
                "Barbe Noire",
                "Bartolomeo",
                "Big Mom",
                "Boa Hancock",
                "Bon Clay",
                "Bonney",
                "Brook",
                "Cavendish",
                "Chopper",
                "Crocodile",
                "Doflamingo",
                "Dragon",
                "Enel",
                "Franky",
                "Fujitora",
                "Garp",
                "Gol D. Roger",
                "Jinbe",
                "Kaido",
                "Kid",
                "Killer",
                "King",
                "Kizaru",
                "Koby",
                "Kuma",
                "Law",
                "Lucci",
                "Luffy",
                "Magellan",
                "Marco",
                "Mihawk",
                "Monet",
                "Moria",
                "Nami",
                "Oden",
                "Perona",
                "Queen",
                "Rayleigh",
                "Robin",
                "Sabo",
                "Sanji",
                "Saturne",
                "Sengoku",
                "Shanks",
                "Shiki",
                "Shirahoshi",
                "Smoker",
                "Tashigi",
                "Teach",
                "Usopp",
                "Vivi",
                "Drake",
                "X Drake", //n'existe pas et génère une erreur 404 intéressante pour les tests
                "Yamato",
                "Zoro"
             });
        }

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                btnSearch.Enabled = false;

                string characterName = CBName.Text;
                if (string.IsNullOrWhiteSpace(characterName))
                    throw new Exception("Veuillez sélectionner ou entrer un personnage.");

                OnePieceResponse character = await _onePieceService.GetOnePieceCharacterAsync(characterName);

                // Afficher les informations
                lblNameR.Text = character.Name ?? "-";
                lblAgeR.Text = character.Age ?? "-";
                lblSizeR.Text = character.Size ?? "-";
                lblBountyR.Text = character.Bounty ?? "-";
                lblJobR.Text = character.Job ?? "-";
                lblStatusR.Text = character.Status ?? "-";

                if (character.Fruit != null && !string.IsNullOrEmpty(character.Fruit.Filename))
                {
                    // On passe l'URL complète contenue dans le JSON
                    await LoadFruitImage(character.Fruit.Filename);
                }
                else
                {
                    PBImageFruit.Image = null;
                }

                // Afficher les infos du fruit du démon
                if (character.Fruit != null)
                {
                    lblFruitR.Text = character.Fruit.Name ?? "-";
                    lblTypeR.Text = character.Fruit.Type ?? "-";
                }
                else
                {
                    lblFruitR.Text = "Aucun";
                    lblTypeR.Text = "-";
                }

                // Afficher les infos de l'équipage
                if (character.Crew != null)
                {
                    lblCrewR.Text = character.Crew.Name ?? "-";
                }
                else
                {
                    lblCrewR.Text = "-";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Erreur",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                ResetLabels();
            }
            finally
            {
                btnSearch.Enabled = true;
            }
        }

        private async Task LoadFruitImage(string imageUrl)
        //Certain personnages n'ont pas d'image de fruit du démon dans la DB, ou une URL invalide

        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    client.Timeout = TimeSpan.FromSeconds(10);
                    var imageBytes = await client.GetByteArrayAsync(imageUrl);

                    using (var ms = new MemoryStream(imageBytes))
                    {
                        PBImageFruit.Image = Image.FromStream(ms);
                        PBImageFruit.SizeMode = PictureBoxSizeMode.Zoom;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erreur chargement image: {ex.Message}");
                PBImageFruit.Image = null;
            }
        }

        private void ResetLabels()
        {
            lblNameR.Text = "-";
            lblAgeR.Text = "-";
            lblSizeR.Text = "-";
            lblBountyR.Text = "-";
            lblJobR.Text = "-";
            lblStatusR.Text = "-";
            lblFruitR.Text = "-";
            lblTypeR.Text = "-";
            lblCrewR.Text = "-";

            if (PBImageFruit != null)
            {
                PBImageFruit.Image = null;
            }
        }
    }
}