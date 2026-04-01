namespace MHX
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            toolStrip1 = new ToolStrip();
            splitterTop = new Splitter();
            statusStrip1 = new StatusStrip();
            splitterBottom = new Splitter();
            splitContainerAA = new SplitContainer();
            splitComponent = new SplitContainer();
            ((System.ComponentModel.ISupportInitialize)splitContainerAA).BeginInit();
            splitContainerAA.Panel2.SuspendLayout();
            splitContainerAA.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitComponent).BeginInit();
            splitComponent.SuspendLayout();
            SuspendLayout();
            // 
            // toolStrip1
            // 
            toolStrip1.Location = new Point(0, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(1667, 25);
            toolStrip1.TabIndex = 1;
            toolStrip1.Text = "toolStrip1";
            // 
            // splitterTop
            // 
            splitterTop.Dock = DockStyle.Top;
            splitterTop.Location = new Point(0, 25);
            splitterTop.Name = "splitterTop";
            splitterTop.Size = new Size(1667, 5);
            splitterTop.TabIndex = 2;
            splitterTop.TabStop = false;
            // 
            // statusStrip1
            // 
            statusStrip1.Location = new Point(0, 776);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(1667, 22);
            statusStrip1.TabIndex = 3;
            statusStrip1.Text = "statusStrip1";
            // 
            // splitterBottom
            // 
            splitterBottom.Dock = DockStyle.Bottom;
            splitterBottom.Location = new Point(0, 773);
            splitterBottom.Name = "splitterBottom";
            splitterBottom.Size = new Size(1667, 3);
            splitterBottom.TabIndex = 4;
            splitterBottom.TabStop = false;
            // 
            // splitContainerAA
            // 
            splitContainerAA.Dock = DockStyle.Fill;
            splitContainerAA.Location = new Point(0, 30);
            splitContainerAA.Name = "splitContainerAA";
            // 
            // splitContainerAA.Panel2
            // 
            splitContainerAA.Panel2.Controls.Add(splitComponent);
            splitContainerAA.Size = new Size(1667, 743);
            splitContainerAA.SplitterDistance = 295;
            splitContainerAA.TabIndex = 5;
            // 
            // splitComponent
            // 
            splitComponent.Dock = DockStyle.Fill;
            splitComponent.Location = new Point(0, 0);
            splitComponent.Name = "splitComponent";
            splitComponent.Size = new Size(1368, 743);
            splitComponent.SplitterDistance = 953;
            splitComponent.TabIndex = 0;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1667, 798);
            Controls.Add(splitContainerAA);
            Controls.Add(splitterBottom);
            Controls.Add(statusStrip1);
            Controls.Add(splitterTop);
            Controls.Add(toolStrip1);
            Name = "Form1";
            Text = "Form1";
            splitContainerAA.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainerAA).EndInit();
            splitContainerAA.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitComponent).EndInit();
            splitComponent.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private ToolStrip toolStrip1;
        private Splitter splitterTop;
        private StatusStrip statusStrip1;
        private Splitter splitterBottom;
        private SplitContainer splitContainerAA;
        private SplitContainer splitComponent;
    }
}
