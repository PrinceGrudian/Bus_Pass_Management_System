<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class NewPass
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.BuspassstdlistBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.BuspassDatabaseDataSet = New Buspass_Magament_System.BuspassDatabaseDataSet()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Dept = New System.Windows.Forms.TextBox()
        Me.Stp = New System.Windows.Forms.TextBox()
        Me.numofdays = New System.Windows.Forms.TextBox()
        Me.Cls = New System.Windows.Forms.TextBox()
        Me.amt = New System.Windows.Forms.TextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.axel = New System.Windows.Forms.TextBox()
        Me.total = New System.Windows.Forms.TextBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Buspassstdlist1BindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.Buspass_std_listTableAdapter = New Buspass_Magament_System.BuspassDatabaseDataSetTableAdapters.Buspass_std_listTableAdapter()
        Me.BuspassstdlistBindingSource1 = New System.Windows.Forms.BindingSource(Me.components)
        Me.Buspass_std_list1TableAdapter = New Buspass_Magament_System.BuspassDatabaseDataSetTableAdapters.Buspass_std_list1TableAdapter()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.Bus_num = New System.Windows.Forms.TextBox()
        Me.Std_nam = New System.Windows.Forms.TextBox()
        Me.Reg_num = New System.Windows.Forms.ComboBox()
        Me.BuspassstdlistBindingSource3 = New System.Windows.Forms.BindingSource(Me.components)
        Me.BuspassDatabaseDataSet122 = New Buspass_Magament_System.BuspassDatabaseDataSet122()
        Me.BuspassstdlistBindingSource2 = New System.Windows.Forms.BindingSource(Me.components)
        Me.BuspassDatabaseDataSet12 = New Buspass_Magament_System.BuspassDatabaseDataSet12()
        Me.Buspass_std_listTableAdapter1 = New Buspass_Magament_System.BuspassDatabaseDataSet12TableAdapters.Buspass_std_listTableAdapter()
        Me.Buspass_std_listTableAdapter2 = New Buspass_Magament_System.BuspassDatabaseDataSet122TableAdapters.Buspass_std_listTableAdapter()
        CType(Me.BuspassstdlistBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.BuspassDatabaseDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Buspassstdlist1BindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.BuspassstdlistBindingSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.BuspassstdlistBindingSource3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.BuspassDatabaseDataSet122, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.BuspassstdlistBindingSource2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.BuspassDatabaseDataSet12, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(13, 13)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(55, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "New Pass"
        '
        'Label2
        '
        Me.Label2.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(177, 99)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(65, 13)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Bus Number"
        '
        'BuspassstdlistBindingSource
        '
        Me.BuspassstdlistBindingSource.DataMember = "Buspass_std_list"
        Me.BuspassstdlistBindingSource.DataSource = Me.BuspassDatabaseDataSet
        '
        'BuspassDatabaseDataSet
        '
        Me.BuspassDatabaseDataSet.DataSetName = "BuspassDatabaseDataSet"
        Me.BuspassDatabaseDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'Label3
        '
        Me.Label3.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(167, 136)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(75, 13)
        Me.Label3.TabIndex = 3
        Me.Label3.Text = "Student Name"
        '
        'Label4
        '
        Me.Label4.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(175, 216)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(68, 13)
        Me.Label4.TabIndex = 4
        Me.Label4.Text = "Departement"
        '
        'Label5
        '
        Me.Label5.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(204, 172)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(32, 13)
        Me.Label5.TabIndex = 5
        Me.Label5.Text = "Class"
        '
        'Label6
        '
        Me.Label6.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(177, 62)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(67, 13)
        Me.Label6.TabIndex = 6
        Me.Label6.Text = "Reg Number"
        '
        'Label7
        '
        Me.Label7.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(193, 250)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(49, 13)
        Me.Label7.TabIndex = 7
        Me.Label7.Text = "Stopping"
        '
        'Label8
        '
        Me.Label8.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(182, 283)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(60, 13)
        Me.Label8.TabIndex = 8
        Me.Label8.Text = "No of Days"
        '
        'Label9
        '
        Me.Label9.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(332, 290)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(14, 13)
        Me.Label9.TabIndex = 9
        Me.Label9.Text = "X"
        '
        'Dept
        '
        Me.Dept.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Dept.Location = New System.Drawing.Point(248, 213)
        Me.Dept.Name = "Dept"
        Me.Dept.Size = New System.Drawing.Size(121, 20)
        Me.Dept.TabIndex = 11
        '
        'Stp
        '
        Me.Stp.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Stp.Location = New System.Drawing.Point(248, 250)
        Me.Stp.Name = "Stp"
        Me.Stp.Size = New System.Drawing.Size(121, 20)
        Me.Stp.TabIndex = 12
        '
        'numofdays
        '
        Me.numofdays.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.numofdays.Location = New System.Drawing.Point(248, 283)
        Me.numofdays.Name = "numofdays"
        Me.numofdays.Size = New System.Drawing.Size(77, 20)
        Me.numofdays.TabIndex = 13
        Me.numofdays.Text = "0"
        '
        'Cls
        '
        Me.Cls.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Cls.Location = New System.Drawing.Point(248, 169)
        Me.Cls.Name = "Cls"
        Me.Cls.Size = New System.Drawing.Size(121, 20)
        Me.Cls.TabIndex = 15
        '
        'amt
        '
        Me.amt.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.amt.Location = New System.Drawing.Point(352, 283)
        Me.amt.Name = "amt"
        Me.amt.Size = New System.Drawing.Size(36, 20)
        Me.amt.TabIndex = 16
        '
        'Label10
        '
        Me.Label10.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(394, 290)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(14, 13)
        Me.Label10.TabIndex = 17
        Me.Label10.Text = "X"
        '
        'axel
        '
        Me.axel.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.axel.Location = New System.Drawing.Point(414, 283)
        Me.axel.Name = "axel"
        Me.axel.Size = New System.Drawing.Size(36, 20)
        Me.axel.TabIndex = 18
        Me.axel.Text = "2"
        '
        'total
        '
        Me.total.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.total.Location = New System.Drawing.Point(246, 325)
        Me.total.Name = "total"
        Me.total.Size = New System.Drawing.Size(123, 20)
        Me.total.TabIndex = 19
        '
        'Label11
        '
        Me.Label11.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(144, 328)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(96, 13)
        Me.Label11.TabIndex = 20
        Me.Label11.Text = "Total Pass Amount"
        '
        'Button1
        '
        Me.Button1.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Button1.Location = New System.Drawing.Point(456, 281)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(75, 23)
        Me.Button1.TabIndex = 21
        Me.Button1.Text = "Calculate"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'Buspassstdlist1BindingSource
        '
        Me.Buspassstdlist1BindingSource.DataMember = "Buspass_std_list1"
        Me.Buspassstdlist1BindingSource.DataSource = Me.BuspassDatabaseDataSet
        '
        'Buspass_std_listTableAdapter
        '
        Me.Buspass_std_listTableAdapter.ClearBeforeFill = True
        '
        'BuspassstdlistBindingSource1
        '
        Me.BuspassstdlistBindingSource1.DataMember = "Buspass_std_list"
        Me.BuspassstdlistBindingSource1.DataSource = Me.BuspassDatabaseDataSet
        '
        'Buspass_std_list1TableAdapter
        '
        Me.Buspass_std_list1TableAdapter.ClearBeforeFill = True
        '
        'Button2
        '
        Me.Button2.Location = New System.Drawing.Point(13, 432)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(75, 23)
        Me.Button2.TabIndex = 23
        Me.Button2.Text = "Log Out"
        Me.Button2.UseVisualStyleBackColor = True
        '
        'Bus_num
        '
        Me.Bus_num.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Bus_num.Location = New System.Drawing.Point(248, 99)
        Me.Bus_num.Name = "Bus_num"
        Me.Bus_num.Size = New System.Drawing.Size(121, 20)
        Me.Bus_num.TabIndex = 15
        '
        'Std_nam
        '
        Me.Std_nam.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Std_nam.Location = New System.Drawing.Point(248, 133)
        Me.Std_nam.Name = "Std_nam"
        Me.Std_nam.Size = New System.Drawing.Size(121, 20)
        Me.Std_nam.TabIndex = 15
        '
        'Reg_num
        '
        Me.Reg_num.DataSource = Me.BuspassstdlistBindingSource3
        Me.Reg_num.DisplayMember = "Reg_num"
        Me.Reg_num.FormattingEnabled = True
        Me.Reg_num.Location = New System.Drawing.Point(248, 62)
        Me.Reg_num.Name = "Reg_num"
        Me.Reg_num.Size = New System.Drawing.Size(121, 21)
        Me.Reg_num.TabIndex = 24
        '
        'BuspassstdlistBindingSource3
        '
        Me.BuspassstdlistBindingSource3.DataMember = "Buspass_std_list"
        Me.BuspassstdlistBindingSource3.DataSource = Me.BuspassDatabaseDataSet122
        '
        'BuspassDatabaseDataSet122
        '
        Me.BuspassDatabaseDataSet122.DataSetName = "BuspassDatabaseDataSet122"
        Me.BuspassDatabaseDataSet122.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'BuspassstdlistBindingSource2
        '
        Me.BuspassstdlistBindingSource2.DataMember = "Buspass_std_list"
        Me.BuspassstdlistBindingSource2.DataSource = Me.BuspassDatabaseDataSet12
        '
        'BuspassDatabaseDataSet12
        '
        Me.BuspassDatabaseDataSet12.DataSetName = "BuspassDatabaseDataSet12"
        Me.BuspassDatabaseDataSet12.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'Buspass_std_listTableAdapter1
        '
        Me.Buspass_std_listTableAdapter1.ClearBeforeFill = True
        '
        'Buspass_std_listTableAdapter2
        '
        Me.Buspass_std_listTableAdapter2.ClearBeforeFill = True
        '
        'NewPass
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(647, 467)
        Me.Controls.Add(Me.Reg_num)
        Me.Controls.Add(Me.Button2)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.Label11)
        Me.Controls.Add(Me.total)
        Me.Controls.Add(Me.axel)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.amt)
        Me.Controls.Add(Me.Bus_num)
        Me.Controls.Add(Me.Std_nam)
        Me.Controls.Add(Me.Cls)
        Me.Controls.Add(Me.numofdays)
        Me.Controls.Add(Me.Stp)
        Me.Controls.Add(Me.Dept)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Name = "NewPass"
        Me.Text = "5"
        CType(Me.BuspassstdlistBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.BuspassDatabaseDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Buspassstdlist1BindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.BuspassstdlistBindingSource1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.BuspassstdlistBindingSource3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.BuspassDatabaseDataSet122, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.BuspassstdlistBindingSource2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.BuspassDatabaseDataSet12, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents Dept As System.Windows.Forms.TextBox
    Friend WithEvents Stp As System.Windows.Forms.TextBox
    Friend WithEvents numofdays As System.Windows.Forms.TextBox
    Friend WithEvents Cls As System.Windows.Forms.TextBox
    Friend WithEvents amt As System.Windows.Forms.TextBox
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents axel As System.Windows.Forms.TextBox
    Friend WithEvents total As System.Windows.Forms.TextBox
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents BuspassDatabaseDataSet As Buspass_Magament_System.BuspassDatabaseDataSet
    Friend WithEvents BuspassstdlistBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents Buspass_std_listTableAdapter As Buspass_Magament_System.BuspassDatabaseDataSetTableAdapters.Buspass_std_listTableAdapter
    Friend WithEvents BuspassstdlistBindingSource1 As System.Windows.Forms.BindingSource
    Friend WithEvents Buspassstdlist1BindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents Buspass_std_list1TableAdapter As Buspass_Magament_System.BuspassDatabaseDataSetTableAdapters.Buspass_std_list1TableAdapter
    Friend WithEvents Button2 As System.Windows.Forms.Button
    Friend WithEvents Bus_num As System.Windows.Forms.TextBox
    Friend WithEvents Std_nam As System.Windows.Forms.TextBox
    Friend WithEvents Reg_num As System.Windows.Forms.ComboBox
    Friend WithEvents BuspassDatabaseDataSet12 As Buspass_Magament_System.BuspassDatabaseDataSet12
    Friend WithEvents BuspassstdlistBindingSource2 As System.Windows.Forms.BindingSource
    Friend WithEvents Buspass_std_listTableAdapter1 As Buspass_Magament_System.BuspassDatabaseDataSet12TableAdapters.Buspass_std_listTableAdapter
    Friend WithEvents BuspassDatabaseDataSet122 As Buspass_Magament_System.BuspassDatabaseDataSet122
    Friend WithEvents BuspassstdlistBindingSource3 As System.Windows.Forms.BindingSource
    Friend WithEvents Buspass_std_listTableAdapter2 As Buspass_Magament_System.BuspassDatabaseDataSet122TableAdapters.Buspass_std_listTableAdapter
End Class
