using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab5bW257238
{
    /*
         * Author: Alvin Vasquez, 000857238
         * Date: 2025-04-19
         * Version: Lab5bW257238
         * Summary: This desktop application is an archive library that selects the lead actor of 
         * The Doctor Who series which connects to Database with over 50 years of television episodes.
         * The are thirteen actors in total for the user to select and view many companions who accompany
         * him on his journeys through space and time.
         * 
         * I, Alvin Vasquez, 000857238, certify that this material is my original work.  
         * No other person's work has been used without due acknowledgement.
         * **/
    public partial class ArchiveForm : Form
    {
        /// <summary>
        /// Initializes a connection string address for the SQL Connection
        /// </summary>
        private readonly string connectionString = "Server=AV1988\\SQLEXPRESS;Database=COMP10204W25_LAB5;Integrated Security=True;";

        /// <summary>
        /// The List Information from the Doctor, Companion, and Episode tables.
        /// </summary>
        private List<Doctor> doctors = new List<Doctor>();
        private List<Companion> companions = new List<Companion>();
        private List<Episode> episodes = new List<Episode>();

        /// <summary>
        /// Initializes SQL connection to SQL Server Management Studio.
        /// </summary>
        public SqlConnection Connection { get; set; }

        /// <summary>
        /// Parameterless constructor that also loads the first actor
        /// and the exit button. It also initializes the Archive Form to 
        /// to establish a connection with the database.
        /// </summary>
        public ArchiveForm()
        {
            InitializeComponent();
            this.Load += ArchiveForm_Load;
            //DoctorComboBox.SelectedIndexChanged += DoctorComboBox_SelectedIndexChanged;
            exitToolStripMenuItem.Click += exitToolStripMenuItem_Click;
        }
        /// <summary>
        /// Event handler that checks if the SQL connection is successful and 
        /// establishes the very first Selected Dr.Who actor to be displayed when loaded.
        /// </summary>
        /// <param name="sender">On Load</param>
        /// <param name="e">
        /// Checks the connection if it's successful, then Loads the name of the Actor in
        /// DoctorComboBox and displays information in the InformationListBox. 
        /// </param>
        private void ArchiveForm_Load(object sender, EventArgs e)
        {
            try
            {
                Connection = new SqlConnection(connectionString);
                //Open the connection
                Connection.Open();
                StatusLabel.Text = "Connected to Database Successfully.";
                //load all three tables
                LoadDataBaseTables(Connection);

                //Bind the DoctorComboBox to the Doctor list
                DoctorComboBox.DataSource = doctors;
                DoctorComboBox.DisplayMember = nameof(Doctor.Actor);
                DoctorComboBox.ValueMember = nameof(Doctor.DoctorId);

                //close the connection
                Connection.Close();
            }
            catch (Exception ex)  
            {
                //Display Database connection status if failed
                StatusLabel.Text = "Database connection failed: " + ex.Message;
            }
        }
        /// <summary>
        /// A utility method that loads the Doctor, Companion, and Episode SQL tables into the desktop application.
        /// </summary>
        /// <param name="connection">Establishes the connection string domain to SQL Server Management Studio.</param>
        private void LoadDataBaseTables(SqlConnection connection)
        {
            //Load Doctor Table from database
            //Establish the SQL command to select the Doctor table with the SQL connection
            using (var command = new SqlCommand("SELECT DOCTORID, ACTOR, SERIES, AGE, DEBUT, PICTURE FROM DOCTOR", connection))
            //Initialize the SQL command to the execution reader
            using (var reader = command.ExecuteReader())
            {
                //store the database data into each respective varaible 
                while (reader.Read())
                {
                    //DOCTORID
                    int doctorId = reader.GetInt32(0);
                    //ACTOR
                    string actor = reader.GetString(1);
                    //SERIES
                    int series = reader.GetInt32(2);
                    //AGE
                    int age = reader.GetInt32(3);
                    //DEBUT
                    string debut = reader.GetString(4);
                    //PICTURE
                    byte[] picture = reader["PICTURE"] as byte[];

                    //add the Doctor's table database information to the doctors list
                    doctors.Add(new Doctor(
                        doctorId,
                        actor,
                        series,
                        age,
                        debut,
                        picture
                        ));
                }
            }

            //Load Companion Table from database
            //Establish the SQL command to select the Doctor table with the SQL connection
            using (var command = new SqlCommand("SELECT NAME, ACTOR, DOCTORID, STORYID FROM COMPANION", connection))
            //Initialize SQL command to the execution reader method
            using (var reader = command.ExecuteReader())
            {
                //store the Companion's Database data into the companions list
                while (reader.Read())
                {
                    companions.Add(new Companion(
                        //NAME
                        reader.GetString(0),
                        //ACTOR
                        reader.GetString(1),
                        //DOCTORID
                        reader.GetInt32(2),
                        //STORYID
                        reader.GetString(3)
                        ));
                }
            }


            //Load Episode Table from database
            //Establish the SQL command to select the Doctor table with the SQL connection
            using (var command = new SqlCommand("SELECT STORYID, SEASON, SEASONYEAR, TITLE FROM EPISODE", connection))
            //Initialize SQL command to the execution reader method
            using (var reader = command.ExecuteReader())
            {
                //Store the Episode's Table Database into episodes list
                while (reader.Read())
                {
                    episodes.Add(new Episode(
                        //STORYID
                        reader.GetString(0),
                        //SEASON
                        reader.GetInt32(1),
                        //SEASONYEAR
                        reader.GetInt32(2),
                        //TITLE
                        reader.GetString(3)
                        ));
                }
            }
        }

        /// <summary>
        /// Event handler that allows the user to select one of the thirteen actors in the Doctor's comboBox control. 
        /// </summary>
        /// <param name="sender">Selected Index Changed.</param>
        /// <param name="e">
        /// Loads the image of the actor in the Doctor PictureBox. Loads the cast of companions affliated with 
        /// the lead actor in the information listbox component. The Status Label displays the load to be successful once the 
        /// operation is complete.
        /// </param>
        private void DoctorComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            //Establish a Doctor instance for the Doctor ComboBox
            Doctor doctor = DoctorComboBox.SelectedItem as Doctor;
            //If no doctor is selected, skip and exit early
            if (doctor == null) return;

            //clear the information listBox
            InformationListBox.Items.Clear();

            //Load the picture of the Doctor, if applicable
            if (DoctorPictureBox.Image != null)
            {
                DoctorPictureBox.Image.Dispose();
                DoctorPictureBox.Image = null;
            }
            if (doctor.Picture != null)
            {
                var memoryStream = new MemoryStream(doctor.Picture);
                DoctorPictureBox.Image = Image.FromStream(memoryStream);
            }


            //Find all companions & their story titles, season, and season year via LINQ
            var query =
                from companion in companions
                where companion.DoctorId == doctor.DoctorId
                join episode in episodes on companion.StoryId equals episode.StoryId
                orderby episode.SeasonYear
                select $"Name: {companion.Name} ({companion.Actor}) | Episode Title: \"{episode.Title}\" | Season: \"{episode.Season}\" | Year Aired: \"{episode.SeasonYear}\"";

            //add each query line to the information listBox 
            foreach (var line in query.Distinct())
                InformationListBox.Items.Add(line);
            //display the status label that the content is loaded successfully
            StatusLabel.Text = $"Loaded\"{doctor.Actor}\" and {InformationListBox.Items.Count} companions(s).";
            
        }
        /// <summary>
        /// exiting tool strip to close the desktop application
        /// </summary>
        /// <param name="sender">On Click</param>
        /// <param name="e">Closes the appliction.</param>
        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
