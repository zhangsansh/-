using gts;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using 插补运动.Properties;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static gts.mc;

namespace 插补运动
{
    public partial class Form1 : Form
    {
        short rtn;
        int axis = 1;
        bool flag = false;
        uint pClock;
        public Form1()
        {
            InitializeComponent();
          
        }

        private void InitGT()
        {
            //打开控制卡
            rtn = gts.mc.GT_Open(0, 1);
            rtn = gts.mc.GT_Reset();  //控制卡复位
            rtn = gts.mc.GT_LoadConfig("GTS800.cfg");
            rtn = gts.mc.GT_ClrSts(1, 8); //清楚状态
            PrintMsg("初始化完成");
            timer1.Enabled = true;
            timer1.Start();
            PrintMsg("计时器启动");
        }
        //创建坐标系
        private void button1_Click(object sender, EventArgs e)
        {

        }
        //建立坐标系函数
        public bool SetCrd()
        {
            mc.TCrdPrm crdPrm = new mc.TCrdPrm();
            crdPrm.dimension = 2;  //建立二位坐标系
            crdPrm.synVelMax = 200;
            crdPrm.synAccMax = 1;
            crdPrm.evenTime = 50;
            crdPrm.profile1 = 1;  //对应X轴
            crdPrm.profile2 = 2; //对应Y轴
            crdPrm.profile3 = 3; //对应Z轴
        }

        private void PrintMsg(string msg)
        {
            string time = DateTime.Now.ToString("HH:mm:ss:fff");
            Invoke(new Action(() =>
            {
                this.listBox1.Items.Add(time + "-->" + msg);
            }));
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            //X轴 下标 0   axis 是1
            axis = comboBox1.SelectedIndex + 1;
            PrintMsg($"切换到{comboBox1.SelectedItem.ToString()}成功,axis为:{axis}");
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            InitGT();
            this.comboBox1.SelectedIndex = 0;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            //获取规划速度
            GT_GetPrfVel((short)axis, out double prfVel, 1, out pClock);
            //textBox5.Text = prfVel.ToString();

            //获取实际速度
            GT_GetEncVel((short)axis, out double encVel, 1, out pClock);
            //textBox9.Text = encVel.ToString();

            //获取规划位置
            GT_GetPrfPos((short)axis, out double prfPos, 1, out pClock);
            //textBox8.Text = prfPos.ToString();

            //获取实际位置
            GT_GetEncPos((short)axis, out double encPos, 1, out pClock);
            //textBox11.Text = encPos.ToString();

            Invoke(new Action(() =>
            {
                if (GetSvSts(1))
                {
                    flag = !flag;
                    //button7.Image = Resources.已上电;
                    PrintMsg("伺服上电成功");
                }
                else
                {
                    flag = !flag;
                    //button7.Image = Resources.未上电;
                    PrintMsg("伺服断电成功");
                }
            }));
        }

        //判断是否上电 Axis轴号
        public bool GetSvSts(int Axis)
        {
            rtn = gts.mc.GT_GetSts((short)Axis, out int pSts, 1, out pClock);

            int i = pSts >> 9;

            if ((pSts & 0x200) != 0)
                return true;
            else
                return false;
        }

    }
}
