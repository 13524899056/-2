using HBHTHPPercolation.MODEL;
using LiveCharts;
using LiveCharts.Configurations;
using LiveCharts.Wpf;
using NLog;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Threading;

namespace HBHTHPPercolation.UI
{
    public partial class FormPresureLiveChart : Form
    {
        private static readonly Logger logger = LogManager.GetCurrentClassLogger();
        public FormPresureLiveChart()
        {
            InitializeComponent();
        }
        private LiveCharts.SeriesCollection series = new LiveCharts.SeriesCollection();



        private DispatcherTimer _timer;
        private Random _random = new Random();
        private Dictionary<String, ChartValues<MeasureModel>> dctChartValues = new Dictionary<String, ChartValues<MeasureModel>>();

        private void FormPresureLiveChart_Load(object sender, EventArgs e)
        {
            //订阅 压力变化
            Program.form.OnDataSend += (a) =>
            {
                Console.WriteLine("图表标接受的新数据了");
                logger.Info("图表标接受的新数据了");
                UpdateData(a);
            };

            Program.form.OnDataCheckBoxSend += (check, title, brush) =>
            {
                Console.WriteLine("图表标接受的新数据了");
                logger.Info("图表标接受的新数据了");
                checkBoxChanged(check, title, brush);
            };

            Program.form.OnFlowRadioButtonSend += (no)=>{
                logger.Info(@"使用流量计{no}", no);
                changeAxisY(no);
            };
            init();
        }

        class MeasureModel
        {
            public DateTime dateTime { get; set; }

            public double value { get; set; }
        }

        private void cartesianChart1_ChildChanged(object sender, System.Windows.Forms.Integration.ChildChangedEventArgs e)
        {

        }


        private void init()
        {
            dctChartValues["1"] = new ChartValues<MeasureModel>();
            dctChartValues["2"] = new ChartValues<MeasureModel>();
            dctChartValues["3"] = new ChartValues<MeasureModel>();
            dctChartValues["4"] = new ChartValues<MeasureModel>();
            dctChartValues["5"] = new ChartValues<MeasureModel>();
            dctChartValues["6"] = new ChartValues<MeasureModel>();
            dctChartValues["7"] = new ChartValues<MeasureModel>();
            // 1. 配置映射：告诉库 X 是时间戳，Y 是数值
            var mapper = Mappers.Xy<MeasureModel>()
                .X(model => model.dateTime.Ticks) // 必须转为 Ticks
                .Y(model => model.value);
            Charting.For<MeasureModel>(mapper);

            // 2. 初始化数据集合

            /*   var now = DateTime.Now;
               var newValue = 0; // 模拟数据
               chartValues = dctChartValues["1"];
               chartValues.Add(new MeasureModel { dateTime = now});
               LineSeries l = new LineSeries
               {

                   Title = "test",
                   Values = chartValues,
                   Stroke = System.Windows.Media.Brushes.Green,
                   PointGeometry = null, // 隐藏数据点以提升性能
                   StrokeThickness = 2
               };

               series.Add(

                      l  );*/



            // 3. 配置 X 轴为时间格式
            var axisX = new LiveCharts.Wpf.Axis
            {
                LabelFormatter = value => value < 0 ? DateTime.Now.ToString("mm:ss") : new DateTime((long)value).ToString("mm:ss"),
                Separator = new Separator { Step = TimeSpan.FromSeconds(10).Ticks }
            };
            cartesianChart1.Series = series;

            cartesianChart1.AxisX.Add(axisX);
           
            var axisY = new LiveCharts.Wpf.Axis
            {
               MinValue = 0,
               MaxValue = 60,
               Tag="0"
            };
            cartesianChart1.AxisY.Add(axisY);

            addKFlowY("瞬时流量", "6");

            addKFlowY("渗透率", "7");
            //cartesianChart1.DisableAnimations = true;
            //series.Remove(l);


            // 4.启动定时器
            //   StartRealTimeUpdate();
        }

        /*  private void StartRealTimeUpdate()
          {
              _timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(500) }; // 每0.5秒更新一次
              _timer.Tick += (s, e) => UpdateData();
              _timer.Start();
          }*/
        /**
         * 
         * 保留一段时间内的压力值，limitTime 设置新的起始时间， 当前时间向前退120s
         * 
         */

        bool keepAllValues = true;
        private void UpdateData(PresureLiveChart presureChart)
        {
             
            if (keepAllValues)
            {
                updateDateKeepAllData(presureChart);
            }
            else
            {
                updateDateNotKeepAllDataV1(presureChart);
            }
        }

        private void updateDateKeepAllData(PresureLiveChart presureChart)
        {
            var now = presureChart.timestamp;
            var limitTime = now.AddSeconds(-120);

            foreach (String key in dctChartValues.Keys)
            {
                var index = Convert.ToInt16(key);
                double nv = presureChart.Presures[index - 1].Value;
                nv = Math.Round(nv, 2, MidpointRounding.AwayFromZero);
                logger.Info("key="+key);
                dctChartValues[key].Add(new MeasureModel { dateTime = now, value = nv });

                var c = dctChartValues[key]; ;
                var a = 0;
            }

            cartesianChart1.AxisX[0].MinValue = limitTime.Ticks;
            cartesianChart1.AxisX[0].MaxValue = now.Ticks;
        }

        /**
         * 优化方法updateDateNotKeepAllData
         */
        private void updateDateNotKeepAllDataV1(PresureLiveChart presureChart)
        {
            var now = presureChart.timestamp;
            var limitTime = now.AddSeconds(-60);

            foreach (String key in dctChartValues.Keys)
            {
                var index = Convert.ToInt16(key);
                if (Program.form.presureCheckBoxes[index - 1].Checked)
                {
                    double nv = presureChart.Presures[index - 1].Value;
                    nv = Math.Round(nv, 2, MidpointRounding.AwayFromZero);
                    ChartValues<MeasureModel> chartValues = dctChartValues[key];
                    chartValues.Add(new MeasureModel { dateTime = now, value = nv });
                    if (chartValues.Count > 0 && chartValues[0].dateTime < limitTime)
                    {
                        chartValues.RemoveAt(0);
                    }
                }
            }

            cartesianChart1.AxisX[0].MinValue = limitTime.Ticks;
            cartesianChart1.AxisX[0].MaxValue = now.Ticks;

        }



        /***
         * deprecated 此方法需优化
         */
        private void updateDateNotKeepAllData(PresureLiveChart presureChart)
        {
            var now = DateTime.Now;
            var limitTime = now.AddSeconds(-120);


            if (Program.form.presureCheckBoxes[0].Checked)
            {
                //  var nv = _random.NextDouble() * 100;
                double nv = presureChart.Presures[0].Value;
                nv = Math.Round(nv, 2, MidpointRounding.AwayFromZero);

                ChartValues<MeasureModel> chartValues = dctChartValues["1"];
                chartValues.Add(new MeasureModel { dateTime = now, value = nv });
                // --- 关键优化：滑动窗口 ---
                // 只保留最近 60 秒的数据，防止内存泄漏和卡顿
                if (chartValues.Count > 0 && chartValues[0].dateTime < limitTime)
                {
                    chartValues.RemoveAt(0);
                }

            }

            if (Program.form.presureCheckBoxes[1].Checked)
            {
                //    var nv = _random.NextDouble() * 100;
                double nv = presureChart.Presures[1].Value;
                nv = Math.Round(nv, 2, MidpointRounding.AwayFromZero);

                ChartValues<MeasureModel> chartValues = dctChartValues["2"];
                chartValues.Add(new MeasureModel { dateTime = now, value = nv });
                // --- 关键优化：滑动窗口 ---
                // 只保留最近 60 秒的数据，防止内存泄漏和卡顿
                if (chartValues.Count > 0 && chartValues[0].dateTime < limitTime)
                {
                    chartValues.RemoveAt(0);
                }

            }

            if (Program.form.presureCheckBoxes[2].Checked)
            {
                //var nv = _random.NextDouble() * 100;
                double nv = presureChart.Presures[2].Value;
                nv = Math.Round(nv, 2, MidpointRounding.AwayFromZero);

                ChartValues<MeasureModel> chartValues = dctChartValues["3"];
                chartValues.Add(new MeasureModel { dateTime = now, value = nv });
                // --- 关键优化：滑动窗口 ---
                // 只保留最近 60 秒的数据，防止内存泄漏和卡顿
                if (chartValues.Count > 0 && chartValues[0].dateTime < limitTime)
                {
                    chartValues.RemoveAt(0);
                }

            }

            if (Program.form.presureCheckBoxes[3].Checked)
            {
                // var nv = _random.NextDouble() * 100;
                double nv = presureChart.Presures[3].Value;
                nv = Math.Round(nv, 2, MidpointRounding.AwayFromZero);

                ChartValues<MeasureModel> chartValues = dctChartValues["4"];
                chartValues.Add(new MeasureModel { dateTime = now, value = nv });
                // --- 关键优化：滑动窗口 ---
                // 只保留最近 60 秒的数据，防止内存泄漏和卡顿
                if (chartValues.Count > 0 && chartValues[0].dateTime < limitTime)
                {
                    chartValues.RemoveAt(0);
                }

            }

            if (Program.form.presureCheckBoxes[4].Checked)
            {
                //  var nv = _random.NextDouble() * 100;
                double nv = presureChart.Presures[4].Value;
                nv = Math.Round(nv, 2, MidpointRounding.AwayFromZero);

                ChartValues<MeasureModel> chartValues = dctChartValues["5"];
                chartValues.Add(new MeasureModel { dateTime = now, value = nv });
                // --- 关键优化：滑动窗口 ---
                // 只保留最近 60 秒的数据，防止内存泄漏和卡顿
                if (chartValues.Count > 0 && chartValues[0].dateTime < limitTime)
                {
                    chartValues.RemoveAt(0);
                }

            }
        }


        String[] titles = { "", "入口压力", "出口压力", "轴压", "围压", "回压","瞬时流量","渗透率" };
        //保留所有chartvalues

        private void checkBoxChanged(bool check, String title, System.Windows.Media.SolidColorBrush brush)
        {
            ChartValues<MeasureModel> chartValues = dctChartValues[title];

            if (check)
            {
                if (!keepAllValues)
                {
                    chartValues = new ChartValues<MeasureModel>();
                }
                dctChartValues[title] = chartValues;

                //  var newValue = _random.NextDouble() * 100; // 模拟数据

                chartValues.Add(new MeasureModel { dateTime = DateTime.Now });

                LineSeries ls = new LineSeries
                {

                    Title = titles[Convert.ToInt16(title)],
                    Values = chartValues,
                    Stroke = brush,
                    PointGeometry = null,//LiveCharts.Wpf.DefaultGeometries.Circle, //=null 隐藏数据点以提升性能 ;设为圆圈
                  //  PointForeground = System.Windows.Media.Brushes.Transparent, // 点的填充：透明（关键）
                  //  PointGeometrySize = 2, // 点的大小
                    StrokeThickness = 1,
                  
                };

               

                LiveCharts.SeriesCollection s = cartesianChart1.Series;
                if (title == "6" || title == "7")
                {
                    ls.ScalesYAt = index(title);
                }
                else
                {
                    ls.ScalesYAt = 0;
                }
                s.Add(ls);
            }
            else
            {
                LiveCharts.SeriesCollection s = cartesianChart1.Series;
                foreach (LineSeries l in s)
                {
                    if (l.Title == titles[Convert.ToInt16(title)])
                    {
                        s.Remove(l);
                       
                        break;
                    }
                }
               

            }
        }

        private void addKFlowY(String title,String tag)
        {
            int maxValue = 10;
            if (tag =="6")
            {
                maxValue = 50;
            }

            if (tag=="7")
            {
                maxValue = 10;
            }
            var rightAxis = new LiveCharts.Wpf.Axis
            {
                Title = title,
                Position = AxisPosition.RightTop,// WPF中是 AxisPosition.Right
                //LabelFormatter = value => value.ToString("N0") + "%",
                MinValue = 0,
                MaxValue = maxValue,
                Tag = tag
            };
            cartesianChart1.AxisY.Add(rightAxis);
            //
        }

        private void changeAxisY(String no)
        {
            if ("1" == no)
            {
                cartesianChart1.AxisY[1].MaxValue = 10;
            }
            else
            {
                cartesianChart1.AxisY[1].MaxValue = 50;
            }
        }

        private int index(String tag)
        {  
            int index = 0;
            for (int i = 0; i<cartesianChart1.AxisY.Count;i++)
            {
                if (tag == (string)cartesianChart1.AxisY[i].Tag)
                {
                   index = i; break;
                }
            }
            return index;
        }

      
       
    }
}
