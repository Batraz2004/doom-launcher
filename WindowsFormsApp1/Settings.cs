using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace WindowsFormsApp1
{
    
    public partial class Settings : Form
    {
        Form1 form1;
        List<String>pathPorts=new List<string>();
        public Settings()
        {
            InitializeComponent();
            pathPorts = File.ReadAllLines(Environment.CurrentDirectory.Replace("bin\\Debug", "ports") + "\\ports.txt").ToList();
            PortsList.Items.AddRange(pathPorts.ToArray());
            Tools.DBPorts = File.ReadAllLines(Environment.CurrentDirectory.Replace(@"bin\Debug", "ports") + @"\ports.txt").ToList();
            
            
            
        }
        
        public Settings(Form1 form)
        {
            InitializeComponent();
            pathPorts = File.ReadAllLines(Environment.CurrentDirectory.Replace("bin\\Debug", "ports") + "\\ports.txt").ToList();
            PortsList.Items.AddRange(pathPorts.ToArray());
            form1 = form;
            
        }
        private void mainToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
            //Form1 form = new Form1();
            //Form1.form.FormClosed += (object s, FormClosedEventArgs ev) => { this.Show(); };//вызываем Событие FormClosed что бы показать скрытую форму

            /* 
            if (form1 != null)
            {   //Application.Run(form1);
                
                form1.Show();
            
            }*/
            
            //form1.Show();

            this.Close();//надо закрыть дочернюю форму, если написать hide(скрытие )повторном запуске придложения выдаст ощибку тк форма запущена в процессах и надо будет либо перезагрузит ьпк либо найти процесс в диспетчерез задач и удалить его 
            
          
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        
        public string strPath(string path)
        {
            return path;
        }
        private void AddPort_Click(object sender, EventArgs e)
        {
            if(openFileDialog1.ShowDialog()==DialogResult.OK)
            {
                //MessageBox.Show(openFileDialog1.FileName);
                foreach (string i in pathPorts)
                {
                    if(i==openFileDialog1.FileName)
                    {
                        MessageBox.Show(i);
                        return;
                        
                    }
                }
                pathPorts.Add(openFileDialog1.FileName);
                PortsList.Items.Add(openFileDialog1.FileName);
                File.WriteAllLines(Environment.CurrentDirectory.Replace("bin\\Debug", "ports") + "\\ports.txt", pathPorts);
                //теперь добавим мод в combobox 1 формы
                //form1.AddModPathInComboBox(openFileDialog1.FileName);
                MessageBox.Show(String.Join(",", Tools.DBPorts));
                Tools.DBPorts.Add(openFileDialog1.FileName);
                
                return;
            }
        }

        private void Remove_Click(object sender, EventArgs e)
        {
           
           
            
            pathPorts.RemoveAt(PortsList.SelectedIndex);//Удаляем из списка
            PortsList.Items.RemoveAt(PortsList.SelectedIndex);//удаляем из ListBox
            File.WriteAllLines(Environment.CurrentDirectory.Replace("bin\\Debug", "ports") + "\\ports.txt", pathPorts);//перезаписываем файл с портами
            Tools.DBPorts=pathPorts;//буфер перезапсываем
           
        }
    }
}
