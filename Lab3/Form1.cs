using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using System.Windows.Forms;
namespace Lab3
{
    public partial class Form1 : Form
    {
        private readonly BindingList<Neuron> _neurons = new BindingList<Neuron>();
        private int ID = 1;

        public Form1()
        {
            InitializeComponent();
            btnSaveXml.Click += btnSaveXml_Click;
            btnLoadXml.Click += btnLoadXml_Click;
            Form1_Load();
        }

        private void Form1_Load()
        {
            dgvNeurons.AutoGenerateColumns = false;
            dgvNeurons.AllowUserToAddRows = false;
            dgvNeurons.AllowUserToDeleteRows = false;
            dgvNeurons.ReadOnly = true;
            dgvNeurons.MultiSelect = false;
            dgvNeurons.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dgvNeurons.Columns.Clear();

            dgvNeurons.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(Neuron.ID),
                HeaderText = "ID",
                Width = 60
            });

            dgvNeurons.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(Neuron.Nazwa),
                HeaderText = "Nazwa",
                Width = 140
            });

            dgvNeurons.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(Neuron.NeuronType),
                HeaderText = "Typ komórki",
                Width = 140
            });

            dgvNeurons.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(Neuron.BrainRegion),
                HeaderText = "Regiony mózgu",
                Width = 140
            });

            dgvNeurons.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(Neuron.opis),
                HeaderText = "Opis",
                Width = 220
            });
            _neurons.Add(new Neuron
            {
                ID = ID++,
                Nazwa = "Ośrodek Wernickego",
                NeuronType = "Kora asocjacyjna",
                BrainRegion = "BA 22",
                opis = "Rozumienie mowy"
            });
            _neurons.Add(new Neuron
            {
                ID = ID++,
                Nazwa = "Ośrodek Broki",
                NeuronType = "Kora ruchowa mowy",
                BrainRegion = "BA 44/45",
                opis = "Artykulacja i generowanie mowy"
            });

            // Szlak wzrokowy (V1 i szlak brzuszny)
            _neurons.Add(new Neuron
            {
                ID = ID++,
                Nazwa = "Kora wzrokowa (V1)",
                NeuronType = "Kora sensoryczna",
                BrainRegion = "BA 17",
                opis = "Pierwotna analiza obrazu"
            });
            _neurons.Add(new Neuron
            {
                ID = ID++,
                Nazwa = "Kora dolnoskroniowa",
                NeuronType = "Kora asocjacyjna",
                BrainRegion = "BA 20",
                opis = "Rozpoznawanie kształtów i twarzy"
            });

            // Kora czuciowo-ruchowa
            _neurons.Add(new Neuron
            {
                ID = ID++,
                Nazwa = "Kora ruchowa (M1)",
                NeuronType = "Neuron ruchowy",
                BrainRegion = "BA 4",
                opis = "Wykonywanie ruchów dowolnych"
            });
            dgvNeurons.DataSource = _neurons;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // Poprawka: using z klamrami dla AddNeuronForm
            using (AddNeuronForm dialog = new AddNeuronForm())
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    _neurons.Add(new Neuron
                    {
                        ID = ID++,
                        Nazwa = dialog.NeuronName,
                        NeuronType = dialog.CellType,
                        BrainRegion = dialog.BrainRegion,
                        opis = dialog.Opis
                    });
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvNeurons.CurrentRow?.DataBoundItem is Neuron neuron)
            {
                _neurons.Remove(neuron);
            }
            else
            {
                MessageBox.Show("Zaznacz wiersz do usunięcia.");
            }
        }

        private void btnSaveCsv_Click(object sender, EventArgs e)
        {
            // Poprawka: Klasyczny using i poprawne przypisanie właściwości
            using (SaveFileDialog saveDialog = new SaveFileDialog())
            {
                saveDialog.Filter = "CSV (*.csv)|*.csv|Wszystkie pliki (*.*)|*.*";
                saveDialog.DefaultExt = "csv";
                saveDialog.AddExtension = true;
                saveDialog.FileName = "neurony.csv";

                if (saveDialog.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    // Poprawka: using z klamrami dla StreamWriter
                    using (StreamWriter writer = new StreamWriter(saveDialog.FileName, false, Encoding.UTF8))
                    {
                        writer.WriteLine("Id;Name;CellType;BrainRegion;Notes");

                        foreach (Neuron neuron in _neurons)
                        {
                            writer.WriteLine(string.Join(";",
                                neuron.ID,
                                CsvEscape(neuron.Nazwa),
                                CsvEscape(neuron.NeuronType),
                                CsvEscape(neuron.BrainRegion),
                                CsvEscape(neuron.opis)));
                        }

                        MessageBox.Show("Zapisano CSV.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Błąd zapisu:\n" + ex.Message);
                }
            }
        }

        private void btnLoadCsv_Click(object sender, EventArgs e)
        {
            // Poprawka: Klasyczny using i poprawne przypisanie właściwości
            using (OpenFileDialog openDialog = new OpenFileDialog())
            {
                openDialog.Filter = "CSV (*.csv)|*.csv|Wszystkie pliki (*.*)|*.*";

                if (openDialog.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    List<Neuron> loaded = new List<Neuron>();
                    int maxId = 0;

                    // Poprawka: using z klamrami dla StreamReader
                    using (StreamReader reader = new StreamReader(openDialog.FileName, Encoding.UTF8))
                    {
                        string line; // Poprawka: usunięto znak zapytania
                        bool firstLine = true;

                        while ((line = reader.ReadLine()) != null)
                        {
                            if (string.IsNullOrWhiteSpace(line))
                                continue;

                            if (firstLine && line.StartsWith("Id;"))
                            {
                                firstLine = false;
                                continue;
                            }

                            firstLine = false;

                            List<string> parts = SplitCsvLine(line);

                            if (parts.Count != 5)
                                throw new InvalidDataException("Niepoprawny wiersz: " + line);

                            Neuron neuron = new Neuron
                            {
                                ID = int.Parse(parts[0]),
                                Nazwa = parts[1],
                                NeuronType = parts[2],
                                BrainRegion = parts[3],
                                opis = parts[4]
                            };

                            loaded.Add(neuron);

                            if (neuron.ID > maxId)
                                maxId = neuron.ID;
                        }
                    } 

                    _neurons.Clear();
                    foreach (Neuron neuron in loaded)
                        _neurons.Add(neuron);

                    ID = maxId + 1;

                    MessageBox.Show("Wczytano CSV.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Błąd odczytu:\n" + ex.Message);
                }
            }
        }

        private void btnGraph_Click(object sender, EventArgs e)
        {
            GraphForm form = new GraphForm(_neurons);
            form.Show();
        }

        private static string CsvEscape(string value)
        {
            if (value == null) value = "";
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        private static List<string> SplitCsvLine(string line)
        {
            List<string> result = new List<string>();
            StringBuilder current = new StringBuilder();
            bool inQuotes = false;

            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];

                if (c == '"')
                {
                    if (inQuotes && i + 1 < line.Length && line[i + 1] == '"')
                    {
                        current.Append('"');
                        i++;
                    }
                    else
                    {
                        inQuotes = !inQuotes;
                    }
                }
                else if (c == ';' && !inQuotes)
                {
                    result.Add(current.ToString());
                    current.Clear();
                }
                else
                {
                    current.Append(c);
                }
            }

            result.Add(current.ToString());
            return result;
        }
        private void SaveToXml(string filePath)
        {
            List<Neuron> neuronsToSave = _neurons.ToList();

            XmlSerializer serializer = new XmlSerializer(typeof(List<Neuron>));
            using (FileStream fs = new FileStream(filePath, FileMode.Create))
            {
                serializer.Serialize(fs, neuronsToSave);
            }

            MessageBox.Show("Zapisano dane do XML.");
        }

        private void LoadFromXml(string filePath)
        {
            XmlSerializer serializer = new XmlSerializer(typeof(List<Neuron>));

            using (FileStream fs = new FileStream(filePath, FileMode.Open))
            {
                List<Neuron> loaded = (List<Neuron>)serializer.Deserialize(fs);

                _neurons.Clear();
                foreach (Neuron neuron in loaded)
                {
                    _neurons.Add(neuron);
                }

                if (_neurons.Count > 0)
                    ID = _neurons.Max(n => n.ID) + 1;
                else
                    ID = 1;
            }

            MessageBox.Show("Wczytano dane z XML.");
        }
        private void btnSaveXml_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog saveDialog = new SaveFileDialog())
            {
                saveDialog.Filter = "XML (*.xml)|*.xml";
                saveDialog.FileName = "neurony.xml";

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        SaveToXml(saveDialog.FileName);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Błąd zapisu XML:\n" + ex.Message);
                    }
                }
            }
        }
        private void btnLoadXml_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openDialog = new OpenFileDialog())
            {
                openDialog.Filter = "XML (*.xml)|*.xml";

                if (openDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        LoadFromXml(openDialog.FileName);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Błąd odczytu XML:\n" + ex.Message);
                    }
                }
            }
        }
    }
}