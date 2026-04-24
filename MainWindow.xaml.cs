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
using System.Collections.Generic;
using System.Linq;

namespace studentlist
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window

    {
       List <Student> students=new List <Student> ();
        public MainWindow()
        {
            InitializeComponent();
        }
        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if(txtName.Text!=" " && int.TryParse(txtMarks.Text, out int marks))
            {
                students.Add (new Student
                {
                    Name = txtName.Text,
                    Marks = marks
                });
                showStudents(students);
                txtName.Clear();
                txtMarks.Clear();
            }
            else
            {
                MessageBox.Show("Enter the correct value");
            }
             
        }

        // Top Students (>80)
        private void Top_Click(object sender, RoutedEventArgs e)
        {
            var result = students.Where(s => s.Marks > 70)
                .Select(s=> s.Name + "-" + s.Marks).ToList();
            lstStudents.ItemsSource = result;
        }

        // Sort by Marks
        private void Sort_Click(object sender, RoutedEventArgs e)
        {
            var result = students.OrderByDescending(s => s.Marks).Select(s => s.Name + "-" + s.Marks).ToList();
            lstStudents.ItemsSource = result;
        }

        // Show Names Only
        //private void Names_Click(object sender, RoutedEventArgs e)
        //{
        //   var result= students.Select(s=> s.Name).ToList();
        //    lstStudents.ItemsSource = result;
        //}

        // Common Display Method using LINQ
        public void showStudents(List <Student> list)
        {
            var result = list.Select (s=>s.Name + "-" +s.Marks).ToList();
            lstStudents.ItemsSource= result;

        }
        
    }
    public class Student
    {
        public string Name;
        public int Marks;
    }
    
}






