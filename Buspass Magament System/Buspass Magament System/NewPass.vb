Imports System.Windows.Forms.Form
Imports System.Data.OleDb

Public Class NewPass
    Private Sub NewPass_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'BuspassDatabaseDataSet122.Buspass_std_list' table. You can move, or remove it, as needed.
        Me.Buspass_std_listTableAdapter2.Fill(Me.BuspassDatabaseDataSet122.Buspass_std_list)
        'TODO: This line of code loads data into the 'BuspassDatabaseDataSet12.Buspass_std_list' table. You can move, or remove it, as needed.
        'Me.Buspass_std_listTableAdapter1.Fill(Me.BuspassDatabaseDataSet12.Buspass_std_list)
        'TODO: This line of code loads data into the 'BuspassDatabaseDataSet.Buspass_std_list' table. You can move, or remove it, as needed.
        'Me.Buspass_std_listTableAdapter.Fill(Me.BuspassDatabaseDataSet.Buspass_std_list)
        'BusNum.Text = "[Select Bus]"
    End Sub
    Private Sub BusNum_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'Me.Buspass_std_list1TableAdapter.Fill2(Me.BuspassDatabaseDataSet.Buspass_std_list1, BusNum.Text)
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
        
    End Sub

    Private Sub Stp_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Stp.TextChanged
        If Stp.Text = "Katteri" Then
            amt.Text = "15"
        End If
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        If amt.Text = "" Then
            MessageBox.Show("Enter Amount")
        End If
        If numofdays.Text = "" Then
            MessageBox.Show("Enter Number of days")
        ElseIf numofdays.Text = "0" Then
            MessageBox.Show("Invalid No of days")
        End If
        Dim nodays As Integer
        Dim amts As Integer
        Dim way As Integer
        nodays = numofdays.Text
        amts = amt.Text
        way = axel.Text
        total.Text = nodays * amts * way
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Form1.Show()
        Me.Close()
    End Sub

    Private Sub Cls_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Cls.TextChanged, Std_nam.TextChanged

    End Sub

    Private Sub Reg_num_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Reg_num.SelectedIndexChanged
        Try
            Dim sql As String
            Dim cmd As New OleDbCommand
            Dim dt As New DataTable
            Dim da As New OleDbDataAdapter
            strcon.Open()
            sql = "Select * from Buspass_std_list where Reg_num like '%" & Reg_num.Text & "%'"
            cmd.Connection = strcon
            cmd.CommandText = sql
            da.SelectCommand = cmd
            da.Fill(dt)
            If dt.Rows.Count > 0 Then
                Bus_num.Text = dt.Rows(0).Item("Bus_Num").ToString
                Std_nam.Text = dt.Rows(0).Item("Student_name").ToString
                Cls.Text = dt.Rows(0).Item("Class").ToString
                Dept.Text = dt.Rows(0).Item("Dept").ToString
                Stp.Text = dt.Rows(0).Item("Stopping").ToString
                amt.Text = dt.Rows(0).Item("Pass_amt")
            End If
        Catch ex As Exception
        Finally
            strcon.Close()
        End Try
        'If ComboBox1.Text = "Abi" Then
        'Regnum.Text = "21UCSC001"
        'Cls.Text = "III CS"
        'Dept.Text = "Computer Science"
        'Stp.Text = "Katteri"
        'End If
    End Sub
End Class