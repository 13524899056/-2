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
    public partial class FormFlowLiveChart : Form
    {
        private static readonly Logger logger = LogManager.GetCurrentClassLogger();
      
        private LiveCharts.SeriesCollection series = new LiveCharts.SeriesCollection();

        private Random _random = new Random();
        private Dictionary<String, ChartValues<MeasureModel>> dctChartValues = new Dictionary<String, ChartValues<MeasureModel>>();
        public FormFlowLiveChart()
        {
            InitializeComponent();
        }

        private void FormFlowLiveChart_Load(object sender, EventArgs e)
        {
            //订阅 压力变化
            Program.form.OnDataFlowSend += (title,speed,total) =>
            {
                Console.WriteLine("flow图表标接受的新数据了");
                logger.Info("flow图表标接受的新数据了");
                UpdateData(title,speed,total);
            };

            Program.form.OnDataFlowCheckBoxSend += (check, title, brush) =>
            {
                Console.WriteLine("图表标接受的新数据了----flow");
                logger.Info("checkbox变化了----flow");
                checkBoxChanged(check, title, brush);
            };

            init();
        }

        class MeasureModel
        {
            public DateTime dateTime { get; set; }

            public double value { get; set; }
        }

        private void init()
        {
            dctChartValues["1"] = new ChartValues<MeasureModel>();
            dctChartValues["2"] = new ChartValues<MeasureModel>();
            dctChartValues["3"] = new ChartValues<MeasureModel>();
            dctChartValues["4"] = new ChartValues<MeasureModel>();
           
            // 1. 配置映射：告诉库 X 是时间戳，Y 是数值
            var mapper = Mappers.Xy<MeasureModel>()
                .X(model => model.dateTime.Ticks) // 必须转为 Ticks
                .Y(model => model.value);
            Charting.For<MeasureModel>(mapper);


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
               MaxValue=60,
               MinValue=0,
            };
            cartesianChart1.AxisY.Add(axisY);

        }

        bool keepAllValues = true;
        private void UpdateData(String title, float speed , float total)
        {
            if (keepAllValues)
            {
                updateDateKeepAllData(title, speed, total);
            }
            else
            {
               // updateDateNotKeepAllDataV1(presureChart);
            }
        }

        private void updateDateKeepAllData(String title, float speed, float total)
        {
            var now = DateTime.Now;
            var limitTime = now.AddSeconds(-60);

            if (title =="1")
            {
                dctChartValues["1"].Add(new MeasureModel { dateTime = now, value = speed });
                dctChartValues["2"].Add(new MeasureModel { dateTime = now, value = total });
            }
            if (title == "2")
            {
                dctChartValues["3"].Add(new MeasureModel { dateTime = now, value = speed });
                dctChartValues["4"].Add(new MeasureModel { dateTime = now, value = total });
            }
            cartesianChart1.AxisX[0].MinValue = limitTime.Ticks;
            cartesianChart1.AxisX[0].MaxValue = now.Ticks;
        }

        /**
         * 优化方法updateDateNotKeepAllData
         */
        private void updateDateNotKeepAllDataV1(PresureLiveChart presureChart)
        {
            var now = DateTime.Now;
            var limitTime = now.AddSeconds(-60);

            foreach (String key in dctChartValues.Keys)
            {
                var index = Convert.ToInt16(key);
                if (Program.form.flowCheckBoxes[index - 1].Checked)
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

        String[] titles = { "", "1流速", "1累积流量", "2流速", "2累积流量" };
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
                   // Values = chartValues,
                    Stroke = brush,
                    PointGeometry = null,//LiveCharts.Wpf.DefaultGeometries.Circle, //=null 隐藏数据点以提升性能 ;设为圆圈
                    //PointForeground = System.Windows.Media.Brushes.Transparent, // 点的填充：透明（关键）
                   // PointGeometrySize = 1, // 点的大小
                    StrokeThickness = 2
                };

                LiveCharts.SeriesCollection s = cartesianChart1.Series;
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

        private void cartesianChart1_ChildChanged(object sender, System.Windows.Forms.Integration.ChildChangedEventArgs e)
        {

        }
    }
}
