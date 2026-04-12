using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CWC202203030226
{
    public partial class Form1 : Form
    {
        //判断连接按钮状态
        private bool isConnect = false;
        private List<IPAddress> ls = new List<IPAddress>();
        //接收数据
        public List<byte> receiveBuffer = new List<byte>();
        //发送数据
        public List<byte> sendBuffer = new List<byte>();
        private TcpClient tc;
        //创建接收线程对象
        private Thread t3;
        //TCPserver
        private List<TcpClient> tcList = new List<TcpClient>();
        private TcpListener t1;
        //创建接收线程对象
        private Thread t2;
        //UDP
        //创建socket对象
        private Socket socket;
        //创建接收线程对象
        private Thread receiveThread;


        public Form1()
        {
            InitializeComponent();
        }
        public static List<IPAddress> GetByNetworkInterFace()
        {
            try
            {
                NetworkInterface[] intf = NetworkInterface.GetAllNetworkInterfaces();
                List<IPAddress> ls = new List<IPAddress>();
                foreach (var item in intf)
                {
                    IPInterfaceProperties adapterPropertis = item.GetIPProperties();
                    UnicastIPAddressInformationCollection coll = adapterPropertis.UnicastAddresses;
                    foreach (UnicastIPAddressInformation col in coll)
                    {
                        if (col.Address.AddressFamily == AddressFamily.InterNetwork)
                        {
                            ls.Add(col.Address);
                        }
                    }
                }
                return ls;
            }
            catch (Exception)
            {
                return new List<IPAddress>();
            }
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            string[] protol = { "UDP", "TCP Client", "TCP Server" };
            cwcProtocolCmb.Items.AddRange(protol);
            cwcProtocolCmb.SelectedIndex = 0;
            cwcIpPortTxt.Text = "10002";
            ls = GetByNetworkInterFace();
            cwcIpAddrCmb.Items.AddRange(ls.ToArray());
            if (ls.Count != 0)
            {
                cwcIpAddrCmb.SelectedIndex = 0;
            }
            cwcIpOtherAddrTxt.Text = "192.168.195.40";
            cwcIpOtherPortTxt.Text = "10001";
            cwcIpAddrCmb.Text = "192.168.*.*";//！！！！！！！！！！！请输入当前主机IP地址否则会报错

            //协议类型判断，udp、tcp
            if (cwcProtocolCmb.SelectedIndex == 0)
            {
                socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
                Console.WriteLine("Binding to IP: " + cwcIpAddrCmb.Text);
                Console.WriteLine("Binding to Port: " + cwcIpPortTxt.Text);

                socket.Bind(new IPEndPoint(IPAddress.Parse(cwcIpAddrCmb.Text), Convert.ToInt32(cwcIpPortTxt.Text)));
            }
            else
            {
                socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                socket.Bind(new IPEndPoint(IPAddress.Parse(cwcIpAddrCmb.Text), Convert.ToInt32(cwcIpPortTxt.Text)));
            }

            //接收线程实例化
            receiveThread = new Thread(receiveData5);
        }
        private void receiveData5()
        {
            EndPoint endPoint = new IPEndPoint(IPAddress.Any, 0);
            byte[] receiveBuffer = new byte[1024];
            try
            {
                while (true)
                {
                    int length = socket.ReceiveFrom(receiveBuffer, ref endPoint);
                    if (length > 0)
                    {
                        Invoke(new Action(() =>
                        {
                            if (cwcReveiveHexChk.Checked)
                            {
                                cwcReceiveRtx.AppendText(endPoint + ":" + BitConverter.ToString(receiveBuffer, 0, length).Replace("-", " "));
                            }
                            else
                            {
                                cwcReceiveRtx.AppendText(endPoint + ":" + Encoding.UTF8.GetString(receiveBuffer, 0, length));
                            }
                            cwcReceiveRtx.AppendText("\r\n");
                        }));
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }


        private void receiveData()
        {
            while (tc != null && tc.Connected)
            {
                int dataLength = tc.Available;
                if (dataLength > 0)
                {
                    byte[] receiveBuff = new byte[dataLength];
                    NetworkStream ns = tc.GetStream();
                    ns.Read(receiveBuff, 0, dataLength);
                    Invoke(new Action(() =>
                    {
                        if (cwcReveiveHexChk.Checked)
                        {
                            cwcReceiveRtx.AppendText(BitConverter.ToString(receiveBuff).Replace("-", " "));
                        }
                        else
                        {
                            cwcReceiveRtx.AppendText(Encoding.UTF8.GetString(receiveBuff));
                        }
                        cwcReceiveRtx.AppendText("\r\n");
                    }));
                }
            }
        }

        private void cwcSendBtn_Click(object sender, EventArgs e)
        {

        }

        private void cwcConnectBtn_Click_1(object sender, EventArgs e)
        {
          
            
                string selectedValue = cwcProtocolCmb.SelectedItem.ToString();
                if (isConnect == false)
                {
                    if (selectedValue == "TCP Client")
                    {
                        tc = new TcpClient();
                        try
                        {
                            tc.Connect(IPAddress.Parse(cwcIpOtherAddrTxt.Text), Convert.ToInt32(cwcIpOtherPortTxt.Text));
                            t3 = new Thread(receiveData);
                            t3.IsBackground = true;
                            t3.Start();
                            cwcConnectBtn.Text = "断开";
                            isConnect = true;
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.ToString());
                        }
                    }
                    else if (selectedValue == "TCP Server")
                    {
                        t1 = new TcpListener(IPAddress.Parse(cwcIpAddrCmb.Text), Convert.ToInt32(cwcIpPortTxt.Text));
                        try
                        {
                            t1.Start();
                            t2 = new Thread(receiveData1);
                            t2.IsBackground = true;
                            t2.Start();
                            cwcConnectBtn.Text = "断开";
                            isConnect = true;
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.ToString());
                        }
                    }
                    else if (selectedValue == "UDP")
                    {
                        if (receiveThread == null || !receiveThread.IsAlive)
                        {
                            receiveThread = new Thread(receiveData5);
                            receiveThread.IsBackground = true;
                            receiveThread.Start();
                        }
                        cwcConnectBtn.Text = "断开";
                        isConnect = true;
                    }
                }
                else
                {
                    if (selectedValue == "TCP Server" && t1 != null)
                    {
                        t1.Stop();
                        t1 = null;
                        t2?.Abort();
                        t2 = null;
                    }
                    if (tc != null)
                    {
                        tc.Close();
                        tc = null;
                        t3?.Abort();
                        t3 = null;
                    }
                    if (socket != null)
                    {
                        socket.Close();
                        receiveThread?.Abort();
                        receiveThread = null;
                    }
                    isConnect = false;
                    cwcConnectBtn.Text = "连接";
                }
            

        }

        private void receiveData1()
        {
            while (true)
            {
                if (t1.Pending())
                {
                    TcpClient tc2 = t1.AcceptTcpClient();
                    tcList.Add(tc2);
                }
                foreach (var tc2 in tcList)
                {
                    int dataLength = tc2.Available;
                    if (dataLength > 0)
                    {
                        byte[] receiveBuff = new byte[dataLength];
                        NetworkStream ns = tc2.GetStream();
                        ns.Read(receiveBuff, 0, dataLength);
                        Invoke(new Action(() =>
                        {
                            if (cwcReveiveHexChk.Checked)
                            {
                                cwcReceiveRtx.AppendText(BitConverter.ToString(receiveBuff).Replace("-", " "));
                            }
                            else
                            {
                                cwcReceiveRtx.AppendText(Encoding.UTF8.GetString(receiveBuff));
                            }
                            cwcReceiveRtx.AppendText("\r\n");
                        }));
                    }
                }
            }
        }

        private void cwcSendBtn_Click_1(object sender, EventArgs e)
        {
            try
            {
                string selectedValue = cwcProtocolCmb.SelectedItem.ToString();
                byte[] sendBuff;

                if (cwcSendHexChk.Checked)
                {
                    string hex = cwcSendRtx.Text.Replace(" ", "");
                    sendBuff = new byte[hex.Length / 2];
                    for (int i = 0; i < sendBuff.Length; i++)
                    {
                        sendBuff[i] = Convert.ToByte(hex.Substring(i * 2, 2), 16);
                    }
                }
                else
                {
                    sendBuff = Encoding.UTF8.GetBytes(cwcSendRtx.Text);
                }

                if (selectedValue == "TCP Client")
                {
                    if (tc != null && tc.Connected)
                    {
                        NetworkStream ns = tc.GetStream();
                        ns.Write(sendBuff, 0, sendBuff.Length);
                    }
                    else
                    {
                        MessageBox.Show("TCP Client 未连接");
                    }
                }
                else if (selectedValue == "TCP Server")
                {
                    foreach (var tc1 in tcList)
                    {
                        if (tc1 != null && tc1.Connected)
                        {
                            NetworkStream ns = tc1.GetStream();
                            ns.Write(sendBuff, 0, sendBuff.Length);
                        }
                        else
                        {
                            MessageBox.Show("TCP Server 客户端未连接");
                        }
                    }
                }
                else if (selectedValue == "UDP")
                {
                    if (socket != null)
                    {
                        EndPoint endPoint = new IPEndPoint(IPAddress.Parse(cwcIpOtherAddrTxt.Text), Convert.ToInt32(cwcIpOtherPortTxt.Text));
                        socket.SendTo(sendBuff, endPoint);
                    }
                    else
                    {
                        MessageBox.Show("UDP socket 未初始化");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"发送数据时出现异常: {ex.Message}");
            }
        }

        private void cwcReveiveHexChk_CheckedChanged(object sender, EventArgs e)
        {
            if (cwcReceiveRtx.Text == "")
            {
                return;
            }
            else
            {
                if (cwcReveiveHexChk.CheckState == CheckState.Checked)
                {
                    cwcReceiveRtx.Text = Transform.ToHexString(receiveBuffer.ToArray(), " ");
                }
                else
                {
                    cwcReceiveRtx.Text = Encoding.GetEncoding("gb2312").GetString(receiveBuffer.ToArray()).Replace("\0", "\\0");
                }
            }
        }


        private void cwcSendHexChk_CheckedChanged(object sender, EventArgs e)
        {
            if (cwcSendRtx.Text == "")
            {
                return;
            }
            else
            {
                if (cwcSendHexChk.CheckState == CheckState.Checked)
                {
                    cwcSendRtx.Text = Transform.ToHexString(sendBuffer.ToArray(), " ");
                }
                else
                {
                    cwcSendRtx.Text = Encoding.GetEncoding("gb2312").GetString(sendBuffer.ToArray()).Replace("\0", "\\0");
                }
            }
        }





        private void clearText()
        {
            cwcReceiveRtx.Text = "";
            cwcSendRtx.Text = "";
            MessageBox.Show("清空成功！");

        }

        private void clearBtn_Click(object sender, EventArgs e)
        {
            clearText();
        }



    }
}
