namespace MHX;

public partial class Form1
{
    // 빈 치구에서 소용량 커패시터 라인의 기생 용량을 재도록 보드에 요청한다.
    // 영점은 보드 RAM 에만 있으므로 전원을 다시 켜거나 모델을 다시 전송하면 새로 재야 한다.
    // 결과는 보드가 TEXT 로 보내 메시지 창에 표시된다.
    private void InitCapZero()
    {
        var button = new ToolStripButton("커패시터 영점");
        button.Click += BtnCapZero_Click;
        toolStrip1.Items.Add(button);

        var cal = new ToolStripButton("커패시터 보정");
        cal.Click += BtnCapCal_Click;
        toolStrip1.Items.Add(cal);
    }

    // 골든 샘플로 레인지별 이득 보정 k 를 구하도록 보드에 요청한다. 보정값은 보드 RAM 에만 있다.
    private void BtnCapCal_Click(object? sender, EventArgs e)
    {
        if (!comm.Connected)
        {
            MessageBox.Show(this, "장치와 연결되어 있지 않습니다.", "커패시터 보정",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var answer = MessageBox.Show(this,
            "골든 샘플(모델의 커패시터 값과 실제 값이 같은 정밀 부품)을 꽂은 상태에서 진행하세요.\r\n" +
            "소용량 커패시터가 있으면 먼저 빈 치구에서 '커패시터 영점'을 실행해야 합니다.\r\n" +
            "보정값은 장치 전원을 다시 켜면 지워집니다.\r\n\r\n" +
            "커패시터 보정을 실행할까요?",
            "커패시터 보정", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
        if (answer != DialogResult.OK) return;

        txtMsg.AppendText("\r\nCapCal request");
        SendSmrxSig(htype.CAPCAL);
    }

    private void BtnCapZero_Click(object? sender, EventArgs e)
    {
        if (!comm.Connected)
        {
            MessageBox.Show(this, "장치와 연결되어 있지 않습니다.", "커패시터 영점",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var answer = MessageBox.Show(this,
            "치구에서 하네스를 모두 뺀 상태에서 진행하세요.\r\n" +
            "모델을 먼저 전송해야 하며, 모델을 다시 전송하거나 장치 전원을 다시 켜면 영점이 지워집니다.\r\n\r\n" +
            "커패시터 영점을 측정할까요?",
            "커패시터 영점", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
        if (answer != DialogResult.OK) return;

        txtMsg.AppendText("\r\nCapZero request");
        SendSmrxSig(htype.CAPZERO);
    }
}
