namespace GAInmateSearch.App;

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
        titleLabel = new Label();
        subtitleLabel = new Label();
        searchButton = new Button();
        selectedFileLabel = new Label();
        selectedFileTextBox = new TextBox();
        processButton = new Button();
        processingSummaryLabel = new Label();
        SuspendLayout();
        // 
        // titleLabel
        // 
        titleLabel.AutoSize = true;
        titleLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
        titleLabel.Location = new Point(34, 29);
        titleLabel.Name = "titleLabel";
        titleLabel.Size = new Size(217, 32);
        titleLabel.TabIndex = 0;
        titleLabel.Text = "GA Inmate Search";
        // 
        // subtitleLabel
        // 
        subtitleLabel.AutoSize = true;
        subtitleLabel.Location = new Point(40, 87);
        subtitleLabel.MaximumSize = new Size(620, 0);
        subtitleLabel.Name = "subtitleLabel";
        subtitleLabel.Size = new Size(581, 30);
        subtitleLabel.TabIndex = 1;
        subtitleLabel.Text = "Choose the CSV file you want to process. Once that file is selected, we can add the import and inmate search workflow.";
        // 
        // searchButton
        // 
        searchButton.Location = new Point(40, 156);
        searchButton.Name = "searchButton";
        searchButton.Size = new Size(148, 38);
        searchButton.TabIndex = 2;
        searchButton.Text = "Browse for CSV";
        searchButton.UseVisualStyleBackColor = true;
        searchButton.Click += SearchButton_Click;
        // 
        // selectedFileLabel
        // 
        selectedFileLabel.AutoSize = true;
        selectedFileLabel.Location = new Point(40, 218);
        selectedFileLabel.Name = "selectedFileLabel";
        selectedFileLabel.Size = new Size(94, 15);
        selectedFileLabel.TabIndex = 3;
        selectedFileLabel.Text = "Selected CSV file";
        // 
        // selectedFileTextBox
        // 
        selectedFileTextBox.Location = new Point(40, 246);
        selectedFileTextBox.Name = "selectedFileTextBox";
        selectedFileTextBox.ReadOnly = true;
        selectedFileTextBox.Size = new Size(706, 23);
        selectedFileTextBox.TabIndex = 4;
        // 
        // processButton
        // 
        processButton.Location = new Point(40, 295);
        processButton.Name = "processButton";
        processButton.Size = new Size(148, 31);
        processButton.TabIndex = 5;
        processButton.Text = "Process Inmate File";
        processButton.UseVisualStyleBackColor = true;
        processButton.Click += ProcessInmate_Click;
        // 
        // processingSummaryLabel
        // 
        processingSummaryLabel.AutoSize = true;
        processingSummaryLabel.Location = new Point(40, 344);
        processingSummaryLabel.MaximumSize = new Size(706, 0);
        processingSummaryLabel.Name = "processingSummaryLabel";
        processingSummaryLabel.Size = new Size(287, 15);
        processingSummaryLabel.TabIndex = 6;
        processingSummaryLabel.Text = "No file has been processed yet. Select a CSV to begin.";
        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(800, 450);
        Controls.Add(processingSummaryLabel);
        Controls.Add(processButton);
        Controls.Add(selectedFileTextBox);
        Controls.Add(selectedFileLabel);
        Controls.Add(searchButton);
        Controls.Add(subtitleLabel);
        Controls.Add(titleLabel);
        MinimumSize = new Size(640, 360);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "GA Inmate Search";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label titleLabel;
    private Label subtitleLabel;
    private Button searchButton;
    private Label selectedFileLabel;
    private TextBox selectedFileTextBox;
    private Button processButton;
    private Label processingSummaryLabel;
}
