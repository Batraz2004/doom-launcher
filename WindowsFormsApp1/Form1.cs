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
using System.Diagnostics;

namespace WindowsFormsApp1
{
    
   

    public partial class Form1 : Form
    {
      

        string mods = "";//что бы в бат файле запустить с эмулятором; ну параметры которые передаюстя в bat файл после того как указываться в том бат файле путь к эмулятору
        List<string> ModsBat = new List<string>();//здесь хранится тоже что в mods только в виде массива а не одной строки
        List<string> Files = new List<string>();//здесь хранятся данные о модах(название мода или карты,путь)
        List<string> Ports = new List<string>();//здесь  хранятся пути и названия эмуляторов 
        List<string> Wads = new List<string>();//вады 
        
        public Form1()
        {
            //MessageBox.Show(Environment.CurrentDirectory.Replace("bin\\Debug", "ModsSave"));
            Files = File.ReadAllLines(Environment.CurrentDirectory.Replace("bin\\Debug", "ModsSave") + "\\Files.txt").ToList();
            ModsBat = File.ReadAllLines(Environment.CurrentDirectory.Replace("bin\\Debug", "ModsSave") + "\\StartFiles.txt").ToList();
            Tools.DBPorts = File.ReadAllLines(Environment.CurrentDirectory.Replace(@"bin\Debug", "ports") + @"\ports.txt").ToList();
            //MessageBox.Show(Files.Count.ToString());
            //MessageBox.Show(string.Join("",ModsBat));
           

            // lines= File.ReadAllLines(Environment.CurrentDirectory.Replace("bin\\Debug", "ModsSave")).ToArray();
            InitializeComponent();
            //надо заполнить именно после метода  InitializeComponent() благодоря жтому методу работает контрлы формы(интерфейс):
            //заишем список модов с прошлого запуска:
            foreach (string i in Files)
            {
                listMods.Items.Add(i);
                
            }
            
            mods =File.ReadAllText(Environment.CurrentDirectory.Replace("bin\\Debug", "ModsSave") + "\\StartFiles.txt");

            //терь запишем список портов в combobox:
            comboBox1.Items.AddRange(File.ReadAllLines(Environment.CurrentDirectory.Replace("\\bin\\Debug", "\\ports") + "\\ports.txt").ToArray());
        }
        
        private void AddMod_Click(object sender, EventArgs e)
        {
            OpenFileDialog search = new OpenFileDialog();//Как FolderSearchDialog но для файлов
            if(search.ShowDialog()==DialogResult.OK)
            {
                FileInfo file = new FileInfo(search.FileName);//используем fileinfo что еще и сохранить имя файла и путь (можно было и с помощью OpenFileDialog.search.FileName)
                listMods.Items.Add(file.Name + "[" + search.FileName + "]");//файл,путь к файлу
                Files.Add(file.Name);
                //File.WriteAllLines(Environment.CurrentDirectory.Replace("bin\\Debug", "ModsSave") + "\\Files.txt", Files);
                mods += " -file \"" + file.FullName + "\"\n";
                
                return;
            }
            
            
        }

        private void SaveModsList_Click(object sender, EventArgs e)
        {
            //File.WriteAllLines(Environment.CurrentDirectory.Replace("bin\\Debug", "ModsSave"), Files);
        }

        private void ClearListButton_Click(object sender, EventArgs e)
        {
            //очищяем список модов в списке,переменой,listbox и в двух файлах 
            listMods.Items.Clear();
            mods = "";
            ModsBat.Clear();
            //очистка файла
            File.WriteAllText(Environment.CurrentDirectory.Replace("bin\\Debug", "ModsSave") + "\\Files.txt", "");
            File.WriteAllText(Environment.CurrentDirectory.Replace("bin\\Debug", "ModsSave") + "\\StartFiles.txt","");
        }

        private void Up_Click(object sender, EventArgs e)
        {
            
        }

        private void AddPort_Click(object sender, EventArgs e)
        {
            OpenFileDialog search = new OpenFileDialog();//Как FolderSearchDialog но для файлов
            if (search.ShowDialog() == DialogResult.OK)
            {
                FileInfo file = new FileInfo(search.FileName);
                //ListPorts.Items.Add(file.Name);//путь к файлу
                
                comboBox1.Items.Add(file.FullName);
                return;
            }
        }

        private void StartButton_Click(object sender, EventArgs e)
        {
            //записать данные в файл
            string start = comboBox1.SelectedItem +" "+mods;//чтоб запустить игур с модом нужно в bat файле указать эмулятор а затем мод 
            File.WriteAllText(Environment.CurrentDirectory.Replace("bin\\Debug", "") + "Start.bat", start);//тут записываем 
            //MessageBox.Show(start + "," + Environment.CurrentDirectory.Replace("bin\\Debug", "") + "\"Start.txt", mods);
            //записть в файл в режиме bat чтоб игра раотала с модами
            MessageBox.Show(start);
            //MessageBox.Show(Environment.CurrentDirectory.Replace("bin\\Debug", "") + "Start.txt".Replace("txt", "bat"));
            //после запуска сохраним наши моды в файл в папке ModsSave так как они записаны в listbox
            using (FileStream fs = new FileStream(Environment.CurrentDirectory.Replace("bin\\Debug", "ModsSave") + "\\StartFiles.txt", FileMode.Create))//сохраняем параметры для запуска bat файла
            {
                using (StreamWriter sw = new StreamWriter(fs))
                {
                    sw.WriteLine(mods);
                }
            }
            //перезапишем список модов в файле (beta):
            using (FileStream fs = new FileStream(Environment.CurrentDirectory.Replace("bin\\Debug", "ModsSave") + "\\Files.txt", FileMode.Create))
            {
                using (StreamWriter sw = new StreamWriter(fs))
                {
                    sw.Write("");
                }
            }
            foreach (var i in listMods.Items)
            {
                //File.WriteAllLines(Environment.CurrentDirectory.Replace("bin\\Debug", "ModsSave") + "\\Files.txt", listMods.i);
                //MessageBox.Show(i.ToString());
                
                using(FileStream fs=new FileStream(Environment.CurrentDirectory.Replace("bin\\Debug", "ModsSave") + "\\Files.txt",FileMode.Append))
                {
                    using(StreamWriter sw=new StreamWriter(fs))
                    {
                        sw.WriteLine(i);
                    }
                }
            }
            Process.Start(Environment.CurrentDirectory.Replace("bin\\Debug", "") + "Start.bat"/*.Replace("txt", "bat")*/);
        }
        //удаление мода
        private void RemMod_Click(object sender, EventArgs e)
        {
            int ind = listMods.SelectedIndex;
            ModsBat.RemoveAt(ind);
            mods =" "+String.Join(" ", ModsBat);
            listMods.Items.RemoveAt(listMods.SelectedIndex);
            //MessageBox.Show(mods);
            //также очистим файлы:
            File.WriteAllText(Environment.CurrentDirectory.Replace("bin\\Debug", "ModsSave") + "\\Files.txt",String.Empty);
            File.WriteAllText(Environment.CurrentDirectory.Replace("bin\\Debug", "ModsSave") + "\\StartFiles.txt", String.Empty);
            

        }

        private void settingsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            /*
            try
            {
                Settings set = new Settings();
                set.Show();
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }*/
            //this.Hide();//написать Close нельзя так как главная форма при закрытий выключится приложение полностью пожтому ее надо не закрыть а скрыть (hide)
            Settings set = new Settings(/*this*/);
            set.ShowDialog();
            //после закрытяи второй формы перезапишем список портов(в форме setings список должен менятся)
            comboBox1.Items.Clear();
           
            foreach(var i in Tools.DBPorts)
            comboBox1.Items.Add(i);
            //Hide();//написать Close нельзя так как главная форма при закрытий выключится приложение полностью пожтому ее надо не закрыть а скрыть (hide)
            
            //Subscribe frm for Callback
            
            
        }
        /*
        public static void formShowNow()
        {
            
        }*/
        
        //static public event add ad;
        public  void AddModPathInComboBox(string path)
        {
            comboBox1.Items.Add(path);
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }

}
