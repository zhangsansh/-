using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 固高点运动
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        #region 全局变量
        bool flag = false;
        short rtn;
        int pos, vel;
        uint clk;
        double prfpos, prfvel, encpos, encvel;

        #endregion

        //初始化
        private void button1_Click(object sender, EventArgs e)
        {
            rtn = gts.mc.GT_Open(0,1);  // 打开控制卡，0表示第一个控制卡，1表示连接方式
            rtn = gts.mc.GT_Reset();  //控制卡复位
            rtn = gts.mc.GT_LoadConfig("GTS800.cfg"); //加载配置文件
            rtn = gts.mc.GT_ClrSts(1, 8); // 清除1-8轴的状态
            timer1.Enabled = true; timer1.Start();
        }
        //清除状态
        private void button2_Click(object sender, EventArgs e)
        {
            rtn = gts.mc.GT_ClrSts(1, 8); // 清除1-8轴的状态信息
        }
        //伺服使能
        private void button3_Click(object sender, EventArgs e)
        {
            if(flag == false)
            {
                gts.mc.GT_AxisOn(1);// 开启第1轴伺服
                button3.Text = "伺服开启";// 更新按钮文本
                flag = !flag; // 切换标志位
            }
            else if(flag == true)
            {
                gts.mc.GT_AxisOff(1); // 关闭第1轴伺服
                button3.Text = "伺服关闭";// 更新按钮文本
                flag = !flag; // 切换标志位
            }
        }
        //位置清零
        private void button4_Click(object sender, EventArgs e)
        {
            gts.mc.GT_ZeroPos(1, 8);  // 将1-8轴的位置清零
        }
        //开始运动
        private void button5_Click(object sender, EventArgs e)
        {
            rtn = gts.mc.GT_PrfTrap(1); // 设置当前轴为点位运动状态 点位运动状态
            gts.mc.TTrapPrm trapPrm;  //定义点位运动结构体变量 存储点位运动的相关信息
            gts.mc.GT_GetTrapPrm(1, out trapPrm);  //获取当前运动变量，复制给trapPrm
            trapPrm.acc = 0.1; //设置加速度
            trapPrm.dec = 0.1; //设置减速度
            trapPrm.smoothTime = 1;//设置平滑时间
            gts.mc.GT_SetTrapPrm(1, ref trapPrm); //设置点位运动参数
            pos += Convert.ToInt32(textBox1.Text);
            vel = Convert.ToInt32(textBox2.Text);
            gts.mc.GT_SetPos(1, pos); //设置点位距离
            gts.mc.GT_SetVel(1, vel); //设置点位速度
            gts.mc.GT_Update(1); //开启点位运动

            //gts.mc.GT_GetJogPrm(1,out )
        }
        //停止运动
        private void button6_Click(object sender, EventArgs e)
        {
            gts.mc.GT_Stop(1,0); //停止运动
        }
        //timer
        private void timer1_Tick(object sender, EventArgs e)
        {
            gts.mc.GT_GetPrfPos(1, out prfpos, 1, out clk); //读取规划位置
            gts.mc.GT_GetEncPos(1, out encpos, 1, out clk); //读取实际位置
            textBox3.Text = prfpos.ToString();
            textBox5.Text = encpos.ToString();
            gts.mc.GT_GetPrfVel(1, out prfvel, 1, out clk); //读取规划速度
            gts.mc.GT_GetEncVel(1, out encvel, 1, out clk); //读取实际速度
            textBox4.Text = prfvel.ToString();
            textBox6.Text = encvel.ToString();
        }
    }
}
