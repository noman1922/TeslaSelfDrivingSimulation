using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace TeslaSimulation
{
      
    // CAR ENTITY CLASS
              
    public class Car
    {
        public int CarId { get; set; }
        public string Model { get; set; }
        public int BatteryLevel { get; set; }
        public int RangeKm { get; set; }
        public string MissionPriority { get; set; }

        public List<string> OperationalLog { get; set; }

        public Car(int id, string model, int battery, int range, string priority)
        {
            // Data validation
            if (battery < 0 || battery > 100)
                throw new ArgumentException("Battery level must be between 0 and 100.");

            CarId = id;
            Model = model;
            BatteryLevel = battery;
            RangeKm = range;
            MissionPriority = priority;
            OperationalLog = new List<string>();
        }

        public void AddLog(string message)
        {
            OperationalLog.Add($"{DateTime.Now}: {message}");
        }
    }


    // DELEGATE & INCIDENT MANAGER
  
    public delegate void AlertHandler(string message);

    public class IncidentManager
    {
        public event AlertHandler AlertRaised;

        public void CheckBattery(Car car)
        {
            if (car.BatteryLevel < 15)
            {
                AlertRaised?.Invoke(
                    $"Critical Alert: Car ID {car.CarId} battery level is very low!"
                );
            }
        }
    }

        
    // MAIN FORM (GUI)
      
    public class MainForm : Form
    {
        private List<Car> cars = new List<Car>();
        private IncidentManager incidentManager = new IncidentManager();

        // Labels
        Label lblCarId = new Label();
        Label lblModel = new Label();
        Label lblBattery = new Label();
        Label lblRange = new Label();
        Label lblPriority = new Label();

        // Input Controls
        TextBox txtCarId = new TextBox();
        TextBox txtModel = new TextBox();
        TextBox txtBattery = new TextBox();
        TextBox txtRange = new TextBox();
        ComboBox cmbPriority = new ComboBox();

        // Buttons
        Button btnAddCar = new Button();
        Button btnSimulate = new Button();

        // Data Grid
        DataGridView grid = new DataGridView();

        public MainForm()
        {
            Text = "Tesla Self-Driving Car Simulation";
            Width = 820;
            Height = 520;

            incidentManager.AlertRaised += ShowAlert;

            // Label text
            lblCarId.Text = "Car ID";
            lblModel.Text = "Model";
            lblBattery.Text = "Battery (%)";
            lblRange.Text = "Range (km)";
            lblPriority.Text = "Mission Priority";

            // Priority options
            cmbPriority.Items.AddRange(new string[] { "High", "Medium", "Low" });

            // Button text
            btnAddCar.Text = "Add Car";
            btnSimulate.Text = "Simulate Incident";

            // Label positions
            lblCarId.SetBounds(20, 20, 150, 20);
            lblModel.SetBounds(20, 55, 150, 20);
            lblBattery.SetBounds(20, 90, 150, 20);
            lblRange.SetBounds(20, 125, 150, 20);
            lblPriority.SetBounds(20, 160, 150, 20);

            // Input positions
            txtCarId.SetBounds(170, 20, 150, 25);
            txtModel.SetBounds(170, 55, 150, 25);
            txtBattery.SetBounds(170, 90, 150, 25);
            txtRange.SetBounds(170, 125, 150, 25);
            cmbPriority.SetBounds(170, 160, 150, 25);

            // Button positions
            btnAddCar.SetBounds(350, 30, 150, 35);
            btnSimulate.SetBounds(350, 80, 150, 35);

            // Grid position
            grid.SetBounds(20, 220, 760, 240);
            grid.ReadOnly = true;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Events
            btnAddCar.Click += AddCar;
            btnSimulate.Click += SimulateIncident;

            // Add controls to form
            Controls.AddRange(new Control[]
            {
                lblCarId, lblModel, lblBattery, lblRange, lblPriority,
                txtCarId, txtModel, txtBattery, txtRange, cmbPriority,
                btnAddCar, btnSimulate, grid
            });
        }

        private void ShowAlert(string message)
        {
            MessageBox.Show(message, "Mission Control Alert");
        }

        private void AddCar(object sender, EventArgs e)
        {
            try
            {
                Car car = new Car(
                    int.Parse(txtCarId.Text),
                    txtModel.Text,
                    int.Parse(txtBattery.Text),
                    int.Parse(txtRange.Text),
                    cmbPriority.Text
                );

                cars.Add(car);
                grid.DataSource = null;
                grid.DataSource = cars;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Input Error");
            }
        }

        private void SimulateIncident(object sender, EventArgs e)
        {
            foreach (var car in cars)
            {
                incidentManager.CheckBattery(car);
            }
        }
    }

    
    // PROGRAM ENTRY POINT
   
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.Run(new MainForm());
        }
    }
}
