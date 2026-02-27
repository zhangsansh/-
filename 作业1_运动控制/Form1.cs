using gts;
using System;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;
using 作业1_运动控制.Properties;
using static gts.mc;

namespace 作业1_运动控制
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        short rtn;
        private bool flag = false;
        double encpos,encvel;
        uint clk, pClock;
        int pos, vel;
        int axis = 1;

        private void Form1_Load(object sender, EventArgs e)
        {
            //初始化 控制卡
            InitGT();
            this.comboBox1.SelectedIndex = 0;
        }
        /// <summary>
        /// 初始化控制卡
        /// </summary>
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

        private void PrintMsg(string msg)
        {
            string time = DateTime.Now.ToString("HH:mm:ss:fff");
            Invoke(new Action(() =>
            {
                this.listBox1.Items.Add(time + "-->" + msg);
            }));
        }
        //int sts;
        private void timer1_Tick(object sender, EventArgs e)
        {
            //获取规划速度
             GT_GetPrfVel((short)axis, out double prfVel, 1, out pClock);
            textBox5.Text = prfVel.ToString();

            //获取实际速度
            GT_GetEncVel((short)axis, out double encVel, 1, out pClock);
            textBox9.Text = encVel.ToString();

            //获取规划位置
            GT_GetPrfPos((short)axis, out double prfPos, 1, out pClock);
            textBox8.Text = prfPos.ToString();

            //获取实际位置
            GT_GetEncPos((short)axis, out double encPos, 1, out pClock);
            textBox11.Text = encPos.ToString();

            //Invoke(new Action(() =>
            //{
            //    if (GetSvSts(1))
            //    {
            //        flag = !flag;
            //        button7.Image = Resources.已上电;
            //        PrintMsg("伺服上电成功");
            //    }
            //    else
            //    {
            //        flag = !flag;
            //        button7.Image = Resources.未上电;
            //        PrintMsg("伺服断电成功");
            //    }
            //}));
        }
        //伺服上电
        private void button1_Click(object sender, EventArgs e)
        {
            
        }
        //绝对运动
        private void button4_Click(object sender, EventArgs e)
        {
            double acc = double.Parse(textBox2.Text);
            double dec = double.Parse(textBox3.Text);
            double vel = double.Parse(textBox4.Text);
            int targetPos = int.Parse(textBox1.Text);

            // 设置 trapezoidal 位置模式
            rtn = mc.GT_PrfTrap(1);
            TTrapPrm trapPrm;
            mc.GT_GetTrapPrm(1, out trapPrm);
            trapPrm.acc = acc;
            trapPrm.dec = dec;
            trapPrm.smoothTime = 1;
            mc.GT_SetTrapPrm(1, ref trapPrm);

            // 设置目标位置和速度
            mc.GT_SetPos(1, targetPos);
            mc.GT_SetVel(1, (int)vel);

            // 启动运动
            mc.GT_Update(1);

            PrintMsg($"轴1 绝对运动到 {targetPos} 启动");
        }

        //伺服断电
        private void button2_Click(object sender, EventArgs e)
        {
            if (flag == true)
            {
                rtn = gts.mc.GT_AxisOff(1); //上电
               
                if(rtn != 0)
                {
                    flag = !flag;
                   
                    button7.BackColor = Color.Red;
                    
                    PrintMsg("伺服断电成功");
                }
               
            }
            else
            {
                PrintMsg("伺服断电失败");
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
        //伺服上电
        private void button7_Click(object sender, EventArgs e)
        {
            if (flag == false)
            {
                rtn = gts.mc.GT_AxisOn(1); //上电

                if (rtn == 0)
                {
                    flag = !flag;
                    button7.Image = Resources.已上电;
                    PrintMsg("伺服上电成功");
                }
                else
                {
                    PrintMsg($"伺服上电失败!错误代码是:{rtn}");
                }

            }
            else if(flag == true)
            {
                rtn = gts.mc.GT_AxisOff(1); //上电

                if (rtn == 0)
                {
                    flag = !flag;
                    button7.Image = Resources.未上电;
                    PrintMsg("伺服断电成功");
                }
                else
                {
                    PrintMsg($"伺服断电失败!错误代码是:{rtn}");
                }
            }
        }

        private void button10_Click(object sender, EventArgs e)
        {
            //复位
            rtn = gts.mc.GT_Reset();  //控制卡复位
            if(rtn == 0)
            {
                PrintMsg("复位执行成功!");
            }
            else
            {
                PrintMsg($"复位执行失败!错误代码是:{rtn}");
            }
        }

        private void button11_Click(object sender, EventArgs e)
        {
            //清除状态
            rtn = gts.mc.GT_ClrSts(1, 8);
            if(rtn == 0)
            {
                PrintMsg("清楚寄存器状态成功!");
            }
            else
            {
                PrintMsg($"清楚寄存器状态失败!错误代码是:{rtn}");
            }
        }

        //轴改变
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            //X轴 下标 0   axis 是1
            axis = comboBox1.SelectedIndex+1;
            PrintMsg($"切换到{comboBox1.SelectedItem.ToString()}成功,axis为:{axis}");
        }
        //左移 按下
        private void button3_MouseDown(object sender, MouseEventArgs e)
        {
            int res = JogNegative(axis,double.Parse(textBox2.Text),double.Parse(textBox3.Text),double.Parse(textBox1.Text));
            if(res == 0)
            {
                PrintMsg($"{comboBox1.SelectedItem.ToString()}左移运动中...");
            }
            else
            {
                PrintMsg($"{comboBox1.SelectedItem.ToString()}运动失败,错误代码:{res}");
            }
        }
        //左移 松开
        private void button3_MouseUp(object sender, MouseEventArgs e)
        {
            rtn = mc.GT_Stop(axis, 0);
            if (rtn == 0)
            {
                PrintMsg($"{comboBox1.SelectedItem.ToString()}左移结束运动...");
            }
            else
            {
                PrintMsg($"{comboBox1.SelectedItem.ToString()}左移结束运动失败,错误代码:{rtn}");
            }
        }

     


        // 通用 Jog
        public int JogPosition(int axis, double acc, double dec, double vel, double smooth = 1)
        {
            TJogPrm jog = new mc.TJogPrm();
            jog.acc = acc;
            jog.dec = dec;
            jog.smooth = smooth;

            int rtn = mc.GT_PrfJog((short)axis);
            rtn = mc.GT_SetJogPrm((short)axis, ref jog);
            rtn = mc.GT_SetVel((short)axis, vel);
            rtn = mc.GT_Update(axis);

            return rtn;
        }
        //右移 按下
        private void button8_MouseDown(object sender, MouseEventArgs e)
        {
            int res = JogPositive(axis, double.Parse(textBox2.Text), double.Parse(textBox3.Text), double.Parse(textBox1.Text));
            if (res == 0)
            {
                PrintMsg($"{comboBox1.SelectedItem.ToString()}右移运动中...");
            }
            else
            {
                PrintMsg($"{comboBox1.SelectedItem.ToString()}运动失败,错误代码:{res}");
            }
        }
        //右移 松开
        private void button8_MouseUp(object sender, MouseEventArgs e)
        {
            rtn = mc.GT_Stop(axis, 0);
            if(rtn == 0)
            {
                PrintMsg($"{comboBox1.SelectedItem.ToString()}右移结束运动...");
            }
            else
            {
                PrintMsg($"{comboBox1.SelectedItem.ToString()}右移结束运动失败,错误代码:{rtn}");
            }
        }
        //相对运动
        private void button9_Click(object sender, EventArgs e)
        {
            int res = RelativePosition(axis, int.Parse(textBox8.Text), double.Parse(textBox2.Text), double.Parse(textBox3.Text), double.Parse(textBox5.Text));
            if(res == 0)
            {
                PrintMsg($"{comboBox1.SelectedItem.ToString()}移动成功!");
            }
            else
            {
                PrintMsg($"{comboBox1.SelectedItem.ToString()}移动失败!错误代码:{res}");
            }
        }
        //回原点
        private void button12_Click(object sender, EventArgs e)
        {
            GoHome_GTS(axis, double.Parse(textBox2.Text), double.Parse(textBox3.Text), 10, 5);
        }



        // 正向 Jog：向右
        public int JogPositive(int axis, double acc, double dec, double vel, double smooth = 1)
        {
            return JogPosition(axis, acc, dec, Math.Abs(vel), smooth);
        }
        //保存
        private void button13_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        // 反向 Jog：向左
        public int JogNegative(int axis, double acc, double dec, double vel, double smooth = 1)
        {
            return JogPosition(axis, acc, dec, -Math.Abs(vel), smooth);
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            mc.TCrdPrm crdPrm = new mc.TCrdPrm();
            crdPrm.dimension = 2;  //建立二位坐标系
            crdPrm.synVelMax = 200;
            crdPrm.synAccMax = 1;
            crdPrm.evenTime = 50;
            crdPrm.profile1 = 1;  //对应X轴
            crdPrm.profile2 = 2; //对应Y轴
            //crdPrm.profile3 = 3; //对应Z轴
            crdPrm.setOriginFlag = 0;  //表示需要指定坐标系的原点坐标的规划位置
            crdPrm.originPos1 = 0;  //规划原点坐标
            crdPrm.originPos2 = 0;
            
            //建立坐标系
            rtn = GT_SetCrdPrm(1, ref crdPrm);
            if(rtn == 0)
            {
                PrintMsg("二维坐标系建立完成");
            }
            else
            {
                PrintMsg("二维坐标系建立失败"+rtn);
            }
        }
        short pRun;
        int segment;
        private void button2_Click_1(object sender, EventArgs e)
        {
            // 即将把数据存入坐标系1的FIFO0中，所以要首先清除此缓存区中的数据 
            rtn = GT_CrdClear(1, 0);
            // 向缓存区写入第一段插补数据 
            rtn = GT_LnXY(
             1,    // 该插补段的坐标系是坐标系1 
             10000, 0,  // 该插补段的终点坐标(50000, 0) 
             10,    // 该插补段的目标速度：100pulse/ms 
             0.1,    // 插补段的加速度：0.1pulse/ms^2 
             0,    // 终点速度为0 
             0);    // 向坐标系1的FIFO0缓存区传递该直线插补数据
                    // 启动坐标系1的FIFO0的插补运动 

            rtn = GT_LnXY(
           1,    // 该插补段的坐标系是坐标系1 
           10000, 10000,  // 该插补段的终点坐标(50000, 0) 
           10,    // 该插补段的目标速度：100pulse/ms 
           0.1,    // 插补段的加速度：0.1pulse/ms^2 
           0,    // 终点速度为0 
           0);    // 向坐标系1的FIFO0缓存区传递该直线插补数据

            rtn = GT_LnXY(
          1,    // 该插补段的坐标系是坐标系1 
          0, 10000,  // 该插补段的终点坐标(50000, 0) 
          10,    // 该插补段的目标速度：100pulse/ms 
          0.1,    // 插补段的加速度：0.1pulse/ms^2 
          0,    // 终点速度为0 
          0);    // 向坐标系1的FIFO0缓存区传递该直线插补数据

            rtn = GT_LnXY(
         1,    // 该插补段的坐标系是坐标系1 
         0, 0,  // 该插补段的终点坐标(50000, 0) 
         10,    // 该插补段的目标速度：100pulse/ms 
         0.1,    // 插补段的加速度：0.1pulse/ms^2 
         0,    // 终点速度为0 
         0);    // 向坐标系1的FIFO0缓存区传递该直线插补数据

            rtn = GT_CrdStart(1, 0);
            // 等待运动完成 
            rtn = GT_CrdStatus(1, out pRun, out segment, 0);
            do
            {
                // 查询坐标系1的FIFO的插补运动状态 
                rtn = GT_CrdStatus(
                1,
                // 坐标系是坐标系1 
                out pRun,
                out segment,
                0);
                // 读取插补运动状态 
                // 读取当前已经完成的插补段数 
                // 查询坐标系1的FIFO0缓存区 
                // 坐标系在运动, 查询到的run的值为1 
            } while (pRun == 1);
            if (rtn == 0)
            {
                PrintMsg("直线完成");
            }
            else
            {
                PrintMsg("直线失败" + rtn);
            }

          
        }

        private void button5_Click(object sender, EventArgs e)
        {
            // 即将把数据存入坐标系1的FIFO0中，所以要首先清除此缓存区中的数据 
            rtn = GT_CrdClear(1, 0);
            rtn = GT_LnXY(
  1,     // 该插补段的坐标系是坐标系1 
  5000, 0,   // 该插补段的终点坐标(200000, 0) 
  10,     // 该插补段的目标速度：100pulse/ms 
  0.1,     // 插补段的加速度：0.1pulse/ms^2 
  0,     // 终点速度为0 
  0);     // 向坐标系1的FIFO0缓存区传递该直线插补数据 

            // 向缓存区写入第二段插补数据，该段数据是以圆心描述方法描述了一个整圆 
            rtn = GT_ArcXYC(
             1,     // 坐标系是坐标系1 
             5000, 0,   // 该圆弧的终点坐标(200000, 0) 
             0, 5000,   // 圆弧插补的圆心相对于起点位置的偏移量(-100000, 0) 
             0,     // 该圆弧是顺时针圆弧 
             10, 0.1,     // 该插补段的加速度：0.1pulse/ms^2 
  0,     // 终点速度为0 
  0);        // 该插补段的目标速度：100pulse/ms
             // 启动坐标系1的FIFO0的插补运动 
            short pRun;
            int segment;
            rtn = GT_CrdStart(1, 0);
            do
            {
                // 查询坐标系1的FIFO的插补运动状态 
                rtn = GT_CrdStatus(
                  1,   // 坐标系是坐标系1 
                  out pRun,  // 读取插补运动状态 
                  out segment, // 读取当前已经完成的插补段数 
                  0);   // 查询坐标系1的FIFO0缓存区 
                        // 坐标系在运动, 查询到的run的值为1 
            } while (pRun == 1);
        }
        //写中字
        private void button14_Click(object sender, EventArgs e)
        {
            // 即将把数据存入坐标系1的FIFO0中，所以要首先清除此缓存区中的数据 
            rtn = GT_CrdClear(1, 0);
            
            // 向缓存区写入第一段插补数据 
            rtn = GT_LnXY(
             1,    // 该插补段的坐标系是坐标系1 
             10000, 0,  // 该插补段的终点坐标(50000, 0) 
             10,    // 该插补段的目标速度：100pulse/ms 
             0.1,    // 插补段的加速度：0.1pulse/ms^2 
             0,    // 终点速度为0 
             0);    // 向坐标系1的FIFO0缓存区传递该直线插补数据
                    // 启动坐标系1的FIFO0的插补运动 

            rtn = GT_LnXY(
           1,    // 该插补段的坐标系是坐标系1 
           10000, 10000,  // 该插补段的终点坐标(50000, 0) 
           10,    // 该插补段的目标速度：100pulse/ms 
           0.1,    // 插补段的加速度：0.1pulse/ms^2 
           0,    // 终点速度为0 
           0);    // 向坐标系1的FIFO0缓存区传递该直线插补数据

            rtn = GT_LnXY(
          1,    // 该插补段的坐标系是坐标系1 
          0, 10000,  // 该插补段的终点坐标(50000, 0) 
          10,    // 该插补段的目标速度：100pulse/ms 
          0.1,    // 插补段的加速度：0.1pulse/ms^2 
          0,    // 终点速度为0 
          0);    // 向坐标系1的FIFO0缓存区传递该直线插补数据

            rtn = GT_LnXY(
         1,    // 该插补段的坐标系是坐标系1 
         0, 0,  // 该插补段的终点坐标(50000, 0) 
         10,    // 该插补段的目标速度：100pulse/ms 
         0.1,    // 插补段的加速度：0.1pulse/ms^2 
         0,    // 终点速度为0 
         0);    // 向坐标系1的FIFO0缓存区传递该直线插补数据

            rtn = GT_CrdStart(1, 0);
            // 等待运动完成 
            rtn = GT_CrdStatus(1, out pRun, out segment, 0);
            do
            {
                // 查询坐标系1的FIFO的插补运动状态 
                rtn = GT_CrdStatus(
                1,
                // 坐标系是坐标系1 
                out pRun,
                out segment,
                0);
                // 读取插补运动状态 
                // 读取当前已经完成的插补段数 
                // 查询坐标系1的FIFO0缓存区 
                // 坐标系在运动, 查询到的run的值为1 
            } while (pRun == 1);
            if (rtn == 0)
            {
                PrintMsg("直线完成");
            }
            else
            {
                PrintMsg("直线失败" + rtn);
            }
            axis = 3;
            JogPositive(axis, double.Parse(textBox2.Text), double.Parse(textBox3.Text), double.Parse(textBox1.Text));
            Thread.Sleep(500);
            mc.GT_Stop(axis, 0);

            rtn = GT_CrdClear(1, 0);
            rtn = GT_LnXY(
             1,    // 该插补段的坐标系是坐标系1 
             5000, 20000,  // 该插补段的终点坐标(50000, 0) 
             10,    // 该插补段的目标速度：100pulse/ms 
             0.1,    // 插补段的加速度：0.1pulse/ms^2 
             0,    // 终点速度为0 
             0);    // 向坐标系1的FIFO0缓存区传递该直线插补数据
                    // 启动坐标系1的FIFO0的插补运动 
           
            rtn = GT_CrdStart(1, 0);
            rtn = GT_CrdStatus(1, out pRun, out segment, 0);
            do
            {
                // 查询坐标系1的FIFO的插补运动状态 
                rtn = GT_CrdStatus(
                1,
                // 坐标系是坐标系1 
                out pRun,
                out segment,
                0);
                // 读取插补运动状态 
                // 读取当前已经完成的插补段数 
                // 查询坐标系1的FIFO0缓存区 
                // 坐标系在运动, 查询到的run的值为1 
            } while (pRun == 1);
            if (rtn == 0)
            {
                PrintMsg("直线完成");
            }
            else
            {
                PrintMsg("直线失败" + rtn);
            }

            JogNegative(axis, double.Parse(textBox2.Text), double.Parse(textBox3.Text), double.Parse(textBox1.Text));
            Thread.Sleep(500);
            mc.GT_Stop(axis, 0);

            rtn = GT_CrdClear(1, 0);
            rtn = GT_LnXY(
             1,    // 该插补段的坐标系是坐标系1 
             5000, -20000,  // 该插补段的终点坐标(50000, 0) 
             10,    // 该插补段的目标速度：100pulse/ms 
             0.1,    // 插补段的加速度：0.1pulse/ms^2 
             0,    // 终点速度为0 
             0);    // 向坐标系1的FIFO0缓存区传递该直线插补数据
                    // 启动坐标系1的FIFO0的插补运动 

            rtn = GT_CrdStart(1, 0);
            rtn = GT_CrdStatus(1, out pRun, out segment, 0);
            do
            {
                // 查询坐标系1的FIFO的插补运动状态 
                rtn = GT_CrdStatus(
                1,
                // 坐标系是坐标系1 
                out pRun,
                out segment,
                0);
                // 读取插补运动状态 
                // 读取当前已经完成的插补段数 
                // 查询坐标系1的FIFO0缓存区 
                // 坐标系在运动, 查询到的run的值为1 
            } while (pRun == 1);
            if (rtn == 0)
            {
                PrintMsg("直线完成");
            }
            else
            {
                PrintMsg("直线失败" + rtn);
            }

        }
        //三维写中字
        private void button15_Click(object sender, EventArgs e)
        {
            rtn = GT_CrdClear(1, 0);
            rtn = GT_LnXYZ(1, 10000, 0, 0, 10, 0.1, 0, 0);
            rtn = GT_LnXYZ(1, 10000, 10000, 0, 10, 0.1, 0, 0);
            rtn = GT_LnXYZ(1, 0, 10000, 0, 10, 0.1, 0, 0);
            rtn = GT_LnXYZ(1, 0, 0, 0, 10, 0.1, 0, 0);
            rtn = GT_LnXYZ(1, 0, 0, 1000, 10, 0.1, 0, 0);
            rtn = GT_LnXYZ(1, 5000, 20000, 1000, 10, 0.1, 0, 0);
            rtn = GT_LnXYZ(1, 5000, 20000, 0, 10, 0.1, 0, 0);
            rtn = GT_LnXYZ(1, 5000, -10000, 0, 10, 0.1, 0, 0);
            rtn = GT_CrdStart(1, 0);
            // 等待运动完成 
            rtn = GT_CrdStatus(1, out pRun, out segment, 0);
            do
            {
                // 查询坐标系1的FIFO的插补运动状态 
                rtn = GT_CrdStatus(
                1,
                // 坐标系是坐标系1 
                out pRun,
                out segment,
                0);
                // 读取插补运动状态 
                // 读取当前已经完成的插补段数 
                // 查询坐标系1的FIFO0缓存区 
                // 坐标系在运动, 查询到的run的值为1 
            } while (pRun == 1);
            if (rtn == 0)
            {
                PrintMsg("直线完成");
            }
            else
            {
                PrintMsg("直线失败" + rtn);
            }
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void button16_Click(object sender, EventArgs e)
        {
            mc.TCrdPrm crdPrm = new mc.TCrdPrm();
            crdPrm.dimension = 3;  //建立三位坐标系
            crdPrm.synVelMax = 200;
            crdPrm.synAccMax = 1;
            crdPrm.evenTime = 50;
            crdPrm.profile1 = 1;  //对应X轴
            crdPrm.profile2 = 2; //对应Y轴
            crdPrm.profile3 = 3; //对应Z轴
            crdPrm.setOriginFlag = 0;  //表示需要指定坐标系的原点坐标的规划位置 设为0就是当前位置为坐标原点
            crdPrm.originPos1 = 0;  //规划原点坐标
            crdPrm.originPos2 = 0;
            crdPrm.originPos3 = 0;

            //建立坐标系
            rtn = GT_SetCrdPrm(1, ref crdPrm);
            if (rtn == 0)
            {
                PrintMsg("二维坐标系建立完成");
            }
            else
            {
                PrintMsg("二维坐标系建立失败" + rtn);
            }
        }
        //画五角星
        private void button17_Click(object sender, EventArgs e)
        {
            rtn = GT_CrdClear(1, 0);

            rtn = GT_LnXY(1, 5000, 5000, 10, 0.1, 0, 0);
            rtn = GT_LnXY(1, 0, 5000, 10, 0.1, 0, 0);
            rtn = GT_LnXY(1, 5000, 0, 10, 0.1, 0, 0);
            rtn = GT_LnXY(1, 2500, 5000, 10, 0.1, 0, 0);
            rtn = GT_LnXY(1, 0, 0, 10, 0.1, 0, 0);
            rtn = GT_CrdStart(1, 0);
            // 等待运动完成 
            rtn = GT_CrdStatus(1, out pRun, out segment, 0);
            do
            {
                // 查询坐标系1的FIFO的插补运动状态 
                rtn = GT_CrdStatus(
                1,
                // 坐标系是坐标系1 
                out pRun,
                out segment,
                0);
                // 读取插补运动状态 
                // 读取当前已经完成的插补段数 
                // 查询坐标系1的FIFO0缓存区 
                // 坐标系在运动, 查询到的run的值为1 
            } while (pRun == 1);
            if (rtn == 0)
            {
                PrintMsg("画五角星完成");
            }
            else
            {
                PrintMsg("画五角星失败" + rtn);
            }
        }

        private void button18_Click(object sender, EventArgs e)
        {
            rtn = GT_CrdClear(1, 0);
            rtn = GT_LnXYZ(1, 10000, 0, 0, 10, 0.1, 0, 0);
            rtn = GT_LnXYZ(1, 10000, 10000, 0, 10, 0.1, 0, 0);
            rtn = GT_LnXYZ(1, 0, 10000, 0, 10, 0.1, 0, 0);
            rtn = GT_LnXYZ(1, 0, 0, 0, 10, 0.1, 0, 0);

            rtn = GT_LnXYZ(1, 0, 10000, -5000, 10, 0.1, 0, 0);
            rtn = GT_LnXYZ(1, 10000, 12000, 0, 10, 0.1, 0, 0);
            rtn = GT_LnXYZ(1, 5000, 20000, 0, 10, 0.1, 0, 0);
            rtn = GT_LnXYZ(1, 10000, 20000, 0, 10, 0.1, 0, 0);

            rtn = GT_LnXYZ(1, 0, 20000, 0, 10, 0.1, 0, 0);

            rtn = GT_LnXYZ(1, 0, 12000, 0, 10, 0.1, 0, 0);

            rtn = GT_LnXYZ(1, 3000, 15000, 0, 10, 0.1, 0, 0);

            rtn = GT_LnXYZ(1, -2000, 20000, -5000, 10, 0.1, 0, 0);

            rtn = GT_LnXYZ(1, -2000, 20000, 0, 10, 0.1, 0, 0);

            rtn = GT_LnXYZ(1, -2000, 0, 0, 10, 0.1, 0, 0);

            rtn = GT_LnXYZ(1, -2000, 20000, 0, 10, 0.1, 0, 0);

            rtn = GT_LnXYZ(1, -4000, 18000, 0, 10, 0.1, 0, 0);

            rtn = GT_LnXYZ(1, -2000, 16000, 0, 10, 0.1, 0, 0);

            rtn = GT_LnXYZ(1, -4000, 14000, 0, 10, 0.1, 0, 0);

            rtn = GT_LnXYZ(1, -2000, 12000, 0, 10, 0.1, 0, 0);
            //
            rtn = GT_LnXYZ(1, -4000, 20000, -5000, 10, 0.1, 0, 0);
            rtn = GT_LnXYZ(1, -4000, 20000, 0, 10, 0.1, 0, 0);
            //王
            rtn = GT_LnXYZ(1, -8000, 20000, 0, 10, 0.1, 0, 0);
            rtn = GT_LnXYZ(1, -8000, 20000, -5000, 10, 0.1, 0, 0);
            rtn = GT_LnXYZ(1, -4000, 15000, 0, 10, 0.1, 0, 0);
            rtn = GT_LnXYZ(1, -8000, 15000, 0, 10, 0.1, 0, 0);
            rtn = GT_LnXYZ(1, -8000, 15000, -5000, 10, 0.1, 0, 0);
            rtn = GT_LnXYZ(1, -4000, 10000, 0, 10, 0.1, 0, 0);
            rtn = GT_LnXYZ(1, -8000, 10000, 0, 10, 0.1, 0, 0);

            //右边
            rtn = GT_LnXYZ(1, -8000, 10000, -5000, 10, 0.1, 0, 0);
            rtn = GT_LnXYZ(1, -10000, 18000, 0, 10, 0.1, 0, 0);
            rtn = GT_LnXYZ(1, -16000, 18000, 0, 10, 0.1, 0, 0);
            rtn = GT_LnXYZ(1, -16000, 18000, -5000, 10, 0.1, 0, 0);
            rtn = GT_LnXYZ(1, -12000, 20000, 0, 10, 0.1, 0, 0);
            rtn = GT_LnXYZ(1, -12000, 17000, 0, 10, 0.1, 0, 0);
            rtn = GT_LnXYZ(1, -14000, 17000, 0, 10, 0.1, 0, 0);
            rtn = GT_LnXYZ(1, -14000, 20000, 0, 10, 0.1, 0, 0);
            rtn = GT_LnXYZ(1, -14000, 20000, -5000, 10, 0.1, 0, 0);
            rtn = GT_LnXYZ(1, -14000, -16000, 0, 10, 0.1, 0, 0);
            rtn = GT_LnXYZ(1, -12000, -16000, 0, 10, 0.1, 0, 0);
            rtn = GT_LnXYZ(1, -12000, -14000, 0, 10, 0.1, 0, 0);
            rtn = GT_LnXYZ(1, -14000, -14000, 0, 10, 0.1, 0, 0);
            rtn = GT_LnXYZ(1, -14000, -16000, 0, 10, 0.1, 0, 0);
            rtn = GT_LnXYZ(1, -14000, -16000, -5000, 10, 0.1, 0, 0);
            rtn = GT_LnXYZ(1, -14000, -14000, 0, 10, 0.1, 0, 0);
            rtn = GT_LnXYZ(1, -12000, -14000, 0, 10, 0.1, 0, 0);
            rtn = GT_LnXYZ(1, -12000, -14000, -5000, 10, 0.1, 0, 0);
            rtn = GT_LnXYZ(1, -12000, -12000, 0, 10, 0.1, 0, 0);
            rtn = GT_LnXYZ(1, -10000, -12000, 0, 10, 0.1, 0, 0);
            rtn = GT_LnXYZ(1, -10000, -12000, -5000, 10, 0.1, 0, 0);
            rtn = GT_LnXYZ(1, -10000, -10000, 0, 10, 0.1, 0, 0);
            rtn = GT_LnXYZ(1, -8000, -10000, 0, 10, 0.1, 0, 0);
            rtn = GT_LnXYZ(1, -8000, -10000, -5000, 10, 0.1, 0, 0);
            rtn = GT_LnXYZ(1, -13000, -17000, 0, 10, 0.1, 0, 0);
            rtn = GT_LnXYZ(1, -13000, -10000, 0, 10, 0.1, 0, 0);

            rtn = GT_CrdStart(1, 0);
            // 等待运动完成 
            rtn = GT_CrdStatus(1, out pRun, out segment, 0);
            do
            {
                // 查询坐标系1的FIFO的插补运动状态 
                rtn = GT_CrdStatus(
                1,
                // 坐标系是坐标系1 
                out pRun,
                out segment,
                0);
                // 读取插补运动状态 
                // 读取当前已经完成的插补段数 
                // 查询坐标系1的FIFO0缓存区 
                // 坐标系在运动, 查询到的run的值为1 
            } while (pRun == 1);
            if (rtn == 0)
            {
                PrintMsg("邵完成");
            }
            else
            {
                PrintMsg("邵失败" + rtn);
            }
        }

        public int RelativePosition(int axis, int Position, double acc, double dec, double vel, double smooth = 1)
        {
            //注意，这里不是jog
            mc.TTrapPrm trapPrm = new mc.TTrapPrm();
            trapPrm.acc = acc;
            trapPrm.dec = dec;

            rtn = mc.GT_PrfTrap((short)axis);
            rtn = mc.GT_SetTrapPrm((short)axis, ref trapPrm);
            rtn = mc.GT_SetVel((short)axis, vel);
            //获取编码器当前的位置
            rtn = mc.GT_GetEncPos((short)axis, out double pValue, 1, out pClock);
            //设置位置:参照的位置+要移动的距离
            rtn = mc.GT_SetPos((short)axis, Convert.ToInt32(pValue + Position));
            rtn = GT_Update(axis);
            return rtn;
        }
        //回原点
        public void GoHome_GTS(int axis, double acc, double dec, double highVel, double lowVel)
        {
            short rtn;
            short indexAxis = (short)axis;
            rtn = GT_ClrSts(indexAxis, 1); //清除状态
            rtn = GT_ZeroPos(indexAxis, 1); //位置清零

            THomePrm homePrm = new THomePrm();
            homePrm.mode = mc.HOME_MODE_LIMIT_HOME; //设置回0模式，限位+Home回原点
            homePrm.moveDir = -1; //正极限
            homePrm.indexDir = 1;
            homePrm.edge = 1; //捕获上升沿
            homePrm.velHigh = highVel;
            homePrm.velLow = lowVel;
            homePrm.acc = acc;
            homePrm.dec = dec;
            homePrm.smoothTime = 10;
            homePrm.searchHomeDistance = 0; //搜寻原点的距离，0代表最大搜索长度
            homePrm.homeOffset = 0;

            THomeStatus pSts; // 回原点的状态

            Thread thread = new Thread(() =>
            {
                GT_GoHome(indexAxis,ref  homePrm);
                do
                {
                    rtn = GT_GetHomeStatus(indexAxis, out pSts);
                    Thread.Sleep(50);

                } while (pSts.run == 1);  //1 正在运动  0 停止运动
                Thread.Sleep(1000);
                GT_ZeroPos(indexAxis, 1);
            });

            thread.IsBackground = true;
            thread.Start();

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
