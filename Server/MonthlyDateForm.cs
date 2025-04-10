using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Client;  // DataManager가 포함된 네임스페이스

namespace Client
{
    public class MonthlyDataForm : Form
    {
        // 필터링을 위한 콤보박스 (연도, 월)
        private ComboBox yearComboBox;
        private ComboBox monthComboBox;
        // 날씨 데이터 표시용 DataGridView
        private DataGridView dataGridView;
        // 새로운 레코드 입력을 위한 그룹박스 내 컨트롤
        private GroupBox newRecordGroupBox;
        private DateTimePicker datePickerNew;
        private TextBox txtTime;
        private TextBox txtWaveHeight;
        private TextBox txtRain;
        private TextBox txtSnow;
        private TextBox txtWindSpeedIn;
        private TextBox txtWindSpeedOut;
        private TextBox txtDirection;
        private TextBox txtSkyIn;
        private TextBox txtSkyOut;
        private Button btnAddRecord;

        public MonthlyDataForm()
        {
            InitializeComponent();

            // DataManager에서 파일 등 데이터를 메모리로 읽어들임
            DataManager.GetInstance().LoadData();

            // 필터용 콤보박스의 초기화
            LoadFilterControls();

            // 기본 선택에 맞춰 데이터 그리드를 로드
            LoadDataForSelectedMonth();
        }

        private void InitializeComponent()
        {
            // 폼 기본 설정
            this.Text = "월별 데이터 조회 및 관리";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(1000, 600);

            // ======================================================
            // 상단 필터 패널 (연도, 월 선택)
            Panel filterPanel = new Panel();
            filterPanel.Dock = DockStyle.Top;
            filterPanel.Height = 40;

            Label lblYear = new Label();
            lblYear.Text = "년:";
            lblYear.Location = new Point(10, 10);
            lblYear.AutoSize = true;

            yearComboBox = new ComboBox();
            yearComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            yearComboBox.Location = new Point(40, 7);
            yearComboBox.Width = 80;
            yearComboBox.SelectedIndexChanged += FilterComboBox_SelectedIndexChanged;

            Label lblMonth = new Label();
            lblMonth.Text = "월:";
            lblMonth.Location = new Point(130, 10);
            lblMonth.AutoSize = true;

            monthComboBox = new ComboBox();
            monthComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            monthComboBox.Location = new Point(160, 7);
            monthComboBox.Width = 80;
            monthComboBox.SelectedIndexChanged += FilterComboBox_SelectedIndexChanged;

            filterPanel.Controls.Add(lblYear);
            filterPanel.Controls.Add(yearComboBox);
            filterPanel.Controls.Add(lblMonth);
            filterPanel.Controls.Add(monthComboBox);

            // ======================================================
            // 중앙: DataGridView 설정 (날씨 데이터 표시)
            dataGridView = new DataGridView();
            dataGridView.Dock = DockStyle.Fill;
            dataGridView.AutoGenerateColumns = false;
            dataGridView.RowHeadersVisible = false;

            // 숨김 컬럼: weatherData 상의 레코드 시작 오프셋 저장 (삭제 시 사용)
            DataGridViewTextBoxColumn colRecordOffset = new DataGridViewTextBoxColumn();
            colRecordOffset.Name = "RecordOffset";
            colRecordOffset.HeaderText = "RecordOffset";
            colRecordOffset.Visible = false;
            dataGridView.Columns.Add(colRecordOffset);

            // 날짜 컬럼
            DataGridViewTextBoxColumn colDate = new DataGridViewTextBoxColumn();
            colDate.Name = "Date";
            colDate.HeaderText = "날짜";
            dataGridView.Columns.Add(colDate);

            // 시간 컬럼
            DataGridViewTextBoxColumn colTime = new DataGridViewTextBoxColumn();
            colTime.Name = "Time";
            colTime.HeaderText = "시간";
            dataGridView.Columns.Add(colTime);

            // 파고
            DataGridViewTextBoxColumn colWaveHeight = new DataGridViewTextBoxColumn();
            colWaveHeight.Name = "WaveHeight";
            colWaveHeight.HeaderText = "파고";
            dataGridView.Columns.Add(colWaveHeight);

            // 비
            DataGridViewTextBoxColumn colRain = new DataGridViewTextBoxColumn();
            colRain.Name = "Rain";
            colRain.HeaderText = "비";
            dataGridView.Columns.Add(colRain);

            // 눈
            DataGridViewTextBoxColumn colSnow = new DataGridViewTextBoxColumn();
            colSnow.Name = "Snow";
            colSnow.HeaderText = "눈";
            dataGridView.Columns.Add(colSnow);

            // 풍속내
            DataGridViewTextBoxColumn colWindSpeedIn = new DataGridViewTextBoxColumn();
            colWindSpeedIn.Name = "WindSpeedIn";
            colWindSpeedIn.HeaderText = "풍속내";
            dataGridView.Columns.Add(colWindSpeedIn);

            // 풍속외
            DataGridViewTextBoxColumn colWindSpeedOut = new DataGridViewTextBoxColumn();
            colWindSpeedOut.Name = "WindSpeedOut";
            colWindSpeedOut.HeaderText = "풍속외";
            dataGridView.Columns.Add(colWindSpeedOut);

            // 풍향
            DataGridViewTextBoxColumn colDirection = new DataGridViewTextBoxColumn();
            colDirection.Name = "Direction";
            colDirection.HeaderText = "풍향";
            dataGridView.Columns.Add(colDirection);

            // [REDACTED]
            DataGridViewTextBoxColumn colSkyIn = new DataGridViewTextBoxColumn();
            colSkyIn.Name = "SkyIn";
            colSkyIn.HeaderText = "[REDACTED]";
            dataGridView.Columns.Add(colSkyIn);

            // [REDACTED]
            DataGridViewTextBoxColumn colSkyOut = new DataGridViewTextBoxColumn();
            colSkyOut.Name = "SkyOut";
            colSkyOut.HeaderText = "[REDACTED]";
            dataGridView.Columns.Add(colSkyOut);

            // 삭제 버튼 컬럼
            DataGridViewButtonColumn colDelete = new DataGridViewButtonColumn();
            colDelete.Name = "Delete";
            colDelete.HeaderText = "삭제";
            colDelete.Text = "삭제";
            colDelete.UseColumnTextForButtonValue = true;
            dataGridView.Columns.Add(colDelete);

            dataGridView.CellContentClick += DataGridView_CellContentClick;

            // ======================================================
            // 하단: 새 데이터 입력을 위한 GroupBox 구성
            newRecordGroupBox = new GroupBox();
            newRecordGroupBox.Text = "새로운 데이터 추가";
            newRecordGroupBox.Dock = DockStyle.Bottom;
            newRecordGroupBox.Height = 120;

            // 새 데이터 입력 컨트롤 (레이블 및 입력필드)
            Label lblNewDate = new Label() { Text = "날짜:", Location = new Point(10, 25), AutoSize = true };
            datePickerNew = new DateTimePicker() { Location = new Point(50, 20), Format = DateTimePickerFormat.Short, Width = 100 };

            Label lblNewTime = new Label() { Text = "시간 (HH:mm):", Location = new Point(160, 25), AutoSize = true };
            txtTime = new TextBox() { Location = new Point(250, 20), Width = 60 };

            Label lblNewWave = new Label() { Text = "파고:", Location = new Point(320, 25), AutoSize = true };
            txtWaveHeight = new TextBox() { Location = new Point(360, 20), Width = 40 };

            Label lblNewRain = new Label() { Text = "비:", Location = new Point(410, 25), AutoSize = true };
            txtRain = new TextBox() { Location = new Point(440, 20), Width = 40 };

            Label lblNewSnow = new Label() { Text = "눈:", Location = new Point(490, 25), AutoSize = true };
            txtSnow = new TextBox() { Location = new Point(520, 20), Width = 40 };

            Label lblNewWindIn = new Label() { Text = "풍속내:", Location = new Point(570, 25), AutoSize = true };
            txtWindSpeedIn = new TextBox() { Location = new Point(630, 20), Width = 40 };

            Label lblNewWindOut = new Label() { Text = "풍속외:", Location = new Point(680, 25), AutoSize = true };
            txtWindSpeedOut = new TextBox() { Location = new Point(740, 20), Width = 40 };

            Label lblNewDirection = new Label() { Text = "풍향:", Location = new Point(10, 60), AutoSize = true };
            txtDirection = new TextBox() { Location = new Point(50, 55), Width = 80 };

            Label lblNewSkyIn = new Label() { Text = "[REDACTED]:", Location = new Point(140, 60), AutoSize = true };
            txtSkyIn = new TextBox() { Location = new Point(190, 55), Width = 40 };

            Label lblNewSkyOut = new Label() { Text = "[REDACTED]:", Location = new Point(240, 60), AutoSize = true };
            txtSkyOut = new TextBox() { Location = new Point(290, 55), Width = 40 };

            btnAddRecord = new Button() { Text = "추가", Location = new Point(350, 55), Width = 80 };
            btnAddRecord.Click += BtnAddRecord_Click;

            // GroupBox에 컨트롤 추가
            newRecordGroupBox.Controls.Add(lblNewDate);
            newRecordGroupBox.Controls.Add(datePickerNew);
            newRecordGroupBox.Controls.Add(lblNewTime);
            newRecordGroupBox.Controls.Add(txtTime);
            newRecordGroupBox.Controls.Add(lblNewWave);
            newRecordGroupBox.Controls.Add(txtWaveHeight);
            newRecordGroupBox.Controls.Add(lblNewRain);
            newRecordGroupBox.Controls.Add(txtRain);
            newRecordGroupBox.Controls.Add(lblNewSnow);
            newRecordGroupBox.Controls.Add(txtSnow);
            newRecordGroupBox.Controls.Add(lblNewWindIn);
            newRecordGroupBox.Controls.Add(txtWindSpeedIn);
            newRecordGroupBox.Controls.Add(lblNewWindOut);
            newRecordGroupBox.Controls.Add(txtWindSpeedOut);
            newRecordGroupBox.Controls.Add(lblNewDirection);
            newRecordGroupBox.Controls.Add(txtDirection);
            newRecordGroupBox.Controls.Add(lblNewSkyIn);
            newRecordGroupBox.Controls.Add(txtSkyIn);
            newRecordGroupBox.Controls.Add(lblNewSkyOut);
            newRecordGroupBox.Controls.Add(txtSkyOut);
            newRecordGroupBox.Controls.Add(btnAddRecord);

            // ======================================================
            // 폼에 컨트롤 배치
            this.Controls.Add(dataGridView);
            this.Controls.Add(newRecordGroupBox);
            this.Controls.Add(filterPanel);
        }

        /// <summary>
        /// 연도와 월에 대한 콤보박스에 값을 채웁니다.
        /// (예제에서는 2020 ~ 2030년, 월은 01 ~ 12)
        /// </summary>
        private void LoadFilterControls()
        {
            // 연도 콤보박스 설정
            yearComboBox.Items.Clear();
            for (int y = 2020; y <= 2030; y++)
            {
                yearComboBox.Items.Add(y.ToString());
            }
            // 현재 연도가 Items에 있다면 인덱스로 지정
            int currentYearIndex = yearComboBox.Items.IndexOf(DateTime.Now.Year.ToString());
            if (currentYearIndex >= 0)
            {
                yearComboBox.SelectedIndex = currentYearIndex;
            }

            // 월 콤보박스 설정
            monthComboBox.Items.Clear();
            for (int m = 1; m <= 12; m++)
            {
                monthComboBox.Items.Add(m.ToString("D2"));
            }
            int currentMonthIndex = monthComboBox.Items.IndexOf(DateTime.Now.Month.ToString("D2"));
            if (currentMonthIndex >= 0)
            {
                monthComboBox.SelectedIndex = currentMonthIndex;
            }
        }



        private void FilterComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadDataForSelectedMonth();
        }

        /// <summary>
        /// DataManager의 GetWeatherRecordsByMonth 메소드를 호출하여 선택한 연/월의 데이터를 DataGridView에 표시합니다.
        /// </summary>
        private void LoadDataForSelectedMonth()
        {
            dataGridView.Rows.Clear();

            int selectedYear = int.Parse(yearComboBox.SelectedItem.ToString());
            int selectedMonth = 4; // int.Parse(monthComboBox.SelectedItem.ToString());
            Console.WriteLine("DDD :  " + selectedYear);

            List<DataManager.WeatherRecord> records = DataManager.GetInstance().GetWeatherRecordsByMonth(selectedYear, selectedMonth);

            foreach (var record in records)
            {
                // record.Date는 YYYYMMDD 정수이므로 DateTime으로 변환 후 문자열 포맷 적용
                int dateVal = record.Date;
                int year = dateVal / 10000;
                int month = (dateVal / 100) % 100;
                int day = dateVal % 100;
                string dateStr = new DateTime(year, month, day).ToShortDateString();

                // record.Time은 정수형 (예: 1230)으로 저장되었으므로 HH:mm 형식으로 변환
                int timeVal = record.Time;
                int hour = timeVal / 100;
                int minute = timeVal % 100;
                string timeStr = string.Format("{0:D2}:{1:D2}", hour, minute);

                // 첫 번째 컬럼은 삭제할 때 사용할 레코드 시작 오프셋(숨김 컬럼)
                dataGridView.Rows.Add(record.Index,
                                      dateStr,
                                      timeStr,
                                      record.WaveHeight,
                                      record.Rain,
                                      record.Snow,
                                      record.WindSpeedIn,
                                      record.WindSpeedOut,
                                      record.Direction,
                                      record.SkyIn,
                                      record.SkyOut);
            }
        }

        /// <summary>
        /// 새 데이터를 입력한 후 “추가” 버튼 클릭 시 호출되어 DataManager.AddWeatherData를 통해 데이터를 추가합니다.
        /// </summary>
        private void BtnAddRecord_Click(object sender, EventArgs e)
        {
            try
            {
                // 날짜 변환: DateTimePicker의 값으로 YYYYMMDD 정수 생성
                DateTime dt = datePickerNew.Value;
                int dateInt = dt.Year * 10000 + dt.Month * 100 + dt.Day;

                // 시간 파싱: "HH:mm" 형식으로 입력된 값을 정수 (예: 12:30 → 1230)로 변환
                string[] timeParts = txtTime.Text.Split(':');
                if (timeParts.Length != 2)
                {
                    MessageBox.Show("시간 형식이 올바르지 않습니다. (HH:mm)");
                    return;
                }
                int hour = int.Parse(timeParts[0]);
                int minute = int.Parse(timeParts[1]);
                int timeInt = hour * 100 + minute;

                byte waveHeight = byte.Parse(txtWaveHeight.Text);
                byte rain = byte.Parse(txtRain.Text);
                byte snow = byte.Parse(txtSnow.Text);
                byte windSpeedIn = byte.Parse(txtWindSpeedIn.Text);
                byte windSpeedOut = byte.Parse(txtWindSpeedOut.Text);
                string direction = txtDirection.Text;
                byte skyIn = byte.Parse(txtSkyIn.Text);
                byte skyOut = byte.Parse(txtSkyOut.Text);

                DataManager dm = DataManager.GetInstance();
                dm.AddWeatherData(dateInt, timeInt, waveHeight, rain, snow, windSpeedIn, windSpeedOut, direction, skyIn, skyOut);

                // 변경된 데이터를 저장
                dm.SaveAll();

                MessageBox.Show("데이터가 추가되었습니다.");

                // 입력 필드 초기화
                txtTime.Clear();
                txtWaveHeight.Clear();
                txtRain.Clear();
                txtSnow.Clear();
                txtWindSpeedIn.Clear();
                txtWindSpeedOut.Clear();
                txtDirection.Clear();
                txtSkyIn.Clear();
                txtSkyOut.Clear();

                // 그리드 새로고침
                LoadDataForSelectedMonth();
            }
            catch (Exception ex)
            {
                MessageBox.Show("데이터 추가 중 오류 발생:\n" + ex.Message);
            }
        }

        /// <summary>
        /// DataGridView의 삭제 버튼 클릭 시 해당 행에 저장된 레코드 오프셋으로 DataManager.RemoveWeatherRecord를 호출합니다.
        /// </summary>
        private void DataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
            if (dataGridView.Columns[e.ColumnIndex].Name == "Delete")
            {
                if (MessageBox.Show("선택한 데이터를 삭제하시겠습니까?", "삭제 확인", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    object obj = dataGridView.Rows[e.RowIndex].Cells["RecordOffset"].Value;
                    if (obj != null)
                    {
                        int recordOffset = (int)obj;
                        DataManager dm = DataManager.GetInstance();
                        if (dm.RemoveWeatherRecord(recordOffset))
                        {
                            dm.SaveAll();
                            MessageBox.Show("데이터가 삭제되었습니다.");
                            LoadDataForSelectedMonth();
                        }
                        else
                        {
                            MessageBox.Show("데이터 삭제에 실패하였습니다.");
                        }
                    }
                }
            }
        }
    }
}
