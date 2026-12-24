Imports System.ComponentModel
Imports System.ComponentModel.Design
Imports System.Drawing
Imports System.Drawing.Design
Imports System.Drawing.Imaging
Imports System.IO
Imports System.IO.Compression
Imports System.Windows.Forms
Imports SkiaSharp
Imports SkottieAnimation = SkiaSharp.Skottie.Animation

''' <summary>
''' کنترل انیمیشن Lottie بر پایه PictureBox (فایل‌های .json و .lottie).
''' در Design Mode فقط عبارت "Lottie Box" نمایش داده می‌شود و انیمیشن لود نمی‌شود؛
''' انیمیشن فقط در زمان اجرا پخش می‌شود.
'''
''' Reference های لازم: System.Windows.Forms, System.Drawing, System.Design, System.IO.Compression
''' NuGet (هم در Class Library و هم در پروژهٔ exe، هم‌نسخه): SkiaSharp, SkiaSharp.Skottie
''' </summary>
<DefaultEvent("FrameChanged")>
<Designer(GetType(LottieAnimatorControlDesigner))>
Public Class LottieAnimatorControl
    Inherits PictureBox

    Private ReadOnly _timer As New System.Windows.Forms.Timer()
    Private ReadOnly _sw As New Stopwatch()
    Private _anim As SkottieAnimation
    Private _current As Bitmap

    Private _lottieFile As String = ""
    Private _fps As Integer = 30
    Private _autoStart As Boolean = True
    Private _loop As Boolean = True
    Private _lastError As String = ""

    Private _pos As Double = 0          ' موقعیت فعلی (ثانیه)
    Private _playStartPos As Double = 0 ' موقعیت هنگام شروع آخرین Play

    Public Event FrameChanged As EventHandler
    Public Event AnimationCompleted As EventHandler

    Public Sub New()
        MyBase.New()
        SizeMode = PictureBoxSizeMode.Zoom
        DoubleBuffered = True
        _timer.Interval = Math.Max(1, 1000 \ _fps)
        AddHandler _timer.Tick, AddressOf TimerTick
    End Sub

    Private Function InDesigner() As Boolean
        Return DesignMode OrElse LicenseManager.UsageMode = LicenseUsageMode.Designtime
    End Function

#Region "Properties"

    <Category("Lottie"), Description("مسیر فایل انیمیشن (.json یا .lottie)؛ کامل یا نسبت به پوشهٔ برنامه")>
    <Editor(GetType(LottieFileNameEditor), GetType(UITypeEditor))>
    <DefaultValue("")>
    Public Property LottieFile As String
        Get
            Return _lottieFile
        End Get
        Set(value As String)
            _lottieFile = If(value, "")
            LoadAnimation()
        End Set
    End Property

    <Category("Lottie"), Description("تعداد رندر در ثانیه (سرعت پخش تغییر نمی‌کند، فقط روانی)")>
    <DefaultValue(30)>
    Public Property FPS As Integer
        Get
            Return _fps
        End Get
        Set(value As Integer)
            _fps = Math.Max(1, Math.Min(1000, value))
            _timer.Interval = Math.Max(1, 1000 \ _fps)
        End Set
    End Property

    <Category("Lottie"), Description("شروع خودکار انیمیشن هنگام اجرا")>
    <DefaultValue(True)>
    Public Property AutoStart As Boolean
        Get
            Return _autoStart
        End Get
        Set(value As Boolean)
            _autoStart = value
        End Set
    End Property

    <Category("Lottie"), Description("تکرار انیمیشن")>
    <DefaultValue(True)>
    Public Property [Loop] As Boolean
        Get
            Return _loop
        End Get
        Set(value As Boolean)
            _loop = value
        End Set
    End Property

    ''' <summary>آخرین خطای لود یا رندر (برای عیب‌یابی در زمان اجرا)</summary>
    <Browsable(False)>
    Public ReadOnly Property LastError As String
        Get
            Return _lastError
        End Get
    End Property

    ''' <summary>تعداد کل فریم‌ها (بر اساس FPS خود فایل Lottie)</summary>
    <Browsable(False)>
    Public ReadOnly Property FrameCount As Integer
        Get
            If _anim Is Nothing Then Return 0
            Return Math.Max(1, CInt(Math.Round(_anim.Duration.TotalSeconds * _anim.Fps)))
        End Get
    End Property

    <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property CurrentFrame As Integer
        Get
            If _anim Is Nothing Then Return 0
            Return Math.Min(FrameCount - 1, CInt(_pos * _anim.Fps))
        End Get
        Set(value As Integer)
            If _anim Is Nothing OrElse _anim.Fps <= 0 Then Return
            value = Math.Max(0, Math.Min(FrameCount - 1, value))
            _pos = value / _anim.Fps
            _playStartPos = _pos
            If _timer.Enabled Then _sw.Restart()
            ShowFrame()
        End Set
    End Property

    ''' <summary>مدت کل انیمیشن (ثانیه)</summary>
    <Browsable(False)>
    Public ReadOnly Property DurationSeconds As Double
        Get
            Return If(_anim Is Nothing, 0, _anim.Duration.TotalSeconds)
        End Get
    End Property

    <Browsable(False)>
    Public ReadOnly Property IsPlaying As Boolean
        Get
            Return _timer.Enabled
        End Get
    End Property

#End Region

#Region "Playback"

    Public Sub Play()
        If _anim Is Nothing OrElse _anim.Duration.TotalSeconds <= 0 Then Return
        If Not _loop AndAlso _pos >= _anim.Duration.TotalSeconds Then _pos = 0
        _playStartPos = _pos
        _sw.Restart()
        _timer.Start()
    End Sub

    Public Sub [Stop]()
        _timer.Stop()
        _sw.Stop()
    End Sub

    Public Sub Restart()
        _pos = 0
        _playStartPos = 0
        ShowFrame()
        Play()
    End Sub

    Private Sub TimerTick(sender As Object, e As EventArgs)
        If _anim Is Nothing Then Return
        Dim dur = _anim.Duration.TotalSeconds
        If dur <= 0 Then Return

        _pos = _playStartPos + _sw.Elapsed.TotalSeconds

        If _pos >= dur Then
            If _loop Then
                _pos = _pos Mod dur
                _playStartPos = _pos
                _sw.Restart()
            Else
                _pos = dur
                _timer.Stop()
                _sw.Stop()
                ShowFrame()
                RaiseEvent AnimationCompleted(Me, EventArgs.Empty)
                Return
            End If
        End If

        ShowFrame()
        RaiseEvent FrameChanged(Me, EventArgs.Empty)
    End Sub

    Private Sub ShowFrame()
        If _anim Is Nothing OrElse IsDisposed Then Return

        Dim bmp = RenderFrame()
        If bmp Is Nothing Then Return

        Dim old = _current
        _current = bmp
        Image = bmp
        If old IsNot Nothing Then old.Dispose()
    End Sub

    ''' <summary>رندر فریم فعلی با حفظ نسبت ابعاد، متناسب با اندازهٔ کنترل</summary>
    Private Function RenderFrame() As Bitmap
        Try
            Dim cw = ClientSize.Width, ch = ClientSize.Height
            Dim aw = _anim.Size.Width, ah = _anim.Size.Height
            If cw <= 0 OrElse ch <= 0 OrElse aw <= 0 OrElse ah <= 0 Then Return Nothing

            Dim s = Math.Min(cw / aw, ch / ah)
            Dim w = Math.Max(1, CInt(aw * s))
            Dim h = Math.Max(1, CInt(ah * s))

            Dim dur = _anim.Duration.TotalSeconds
            Dim progress = If(dur > 0, Math.Min(1.0, _pos / dur), 0.0)

            Dim bmp As New Bitmap(w, h, PixelFormat.Format32bppPArgb)
            Dim data = bmp.LockBits(New Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format32bppPArgb)
            Try
                Dim info As New SKImageInfo(w, h, SKColorType.Bgra8888, SKAlphaType.Premul)
                Using surface = SKSurface.Create(info, data.Scan0, data.Stride)
                    surface.Canvas.Clear(SKColors.Transparent)
                    _anim.Seek(progress)
                    _anim.Render(surface.Canvas, SKRect.Create(w, h))
                End Using
            Finally
                bmp.UnlockBits(data)
            End Try
            Return bmp
        Catch ex As Exception
            _lastError = ex.GetType().Name & ": " & ex.Message
            Return Nothing
        End Try
    End Function

#End Region

#Region "Load"

    Private Sub LoadAnimation()
        ' در Designer چیزی لود نمی‌شود (فقط مسیر ذخیره می‌شود)
        If InDesigner() Then
            Invalidate()
            Return
        End If

        Dim wasPlaying = _timer.Enabled
        _timer.Stop()
        _sw.Reset()

        Image = Nothing
        If _current IsNot Nothing Then _current.Dispose() : _current = Nothing
        If _anim IsNot Nothing Then _anim.Dispose() : _anim = Nothing
        _pos = 0
        _playStartPos = 0
        _lastError = ""

        Try
            If Not String.IsNullOrWhiteSpace(_lottieFile) Then
                Dim p = If(Path.IsPathRooted(_lottieFile), _lottieFile,
                           Path.Combine(AppDomain.CurrentDomain.BaseDirectory, _lottieFile))
                If Not File.Exists(p) Then
                    _lastError = "File not found: " & p
                Else
                    Dim a As SkottieAnimation = Nothing
                    If SkottieAnimation.TryParse(ReadLottieText(p), a) Then
                        _anim = a
                    Else
                        _lastError = "Skottie could not parse the animation JSON"
                    End If
                End If
            End If
        Catch ex As Exception
            _anim = Nothing
            _lastError = ex.GetType().Name & ": " & ex.Message
        End Try

        ShowFrame()
        If wasPlaying Then Play()
    End Sub

    ''' <summary>متن JSON را از فایل .json یا .lottie (ZIP) می‌خواند</summary>
    Private Shared Function ReadLottieText(filePath As String) As String
        If Not String.Equals(Path.GetExtension(filePath), ".lottie", StringComparison.OrdinalIgnoreCase) Then
            Return File.ReadAllText(filePath)
        End If

        Using fs As New FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read)
            Using zip As New ZipArchive(fs, ZipArchiveMode.Read)
                Dim best As ZipArchiveEntry = Nothing
                For Each e In zip.Entries
                    Dim n = e.FullName.Replace("\"c, "/"c).ToLowerInvariant()
                    If Not n.EndsWith(".json") OrElse n = "manifest.json" Then Continue For
                    If n.StartsWith("animations/") OrElse n.StartsWith("a/") Then
                        best = e
                        Exit For
                    End If
                    If best Is Nothing Then best = e
                Next

                If best Is Nothing Then Throw New InvalidDataException("No animation JSON found in .lottie file")

                Using sr As New StreamReader(best.Open(), System.Text.Encoding.UTF8)
                    Return sr.ReadToEnd()
                End Using
            End Using
        End Using
    End Function

#End Region

#Region "Overrides"

    ''' <summary>در Design Mode فقط یک کادر خط‌چین با عبارت Lottie Box رسم می‌شود</summary>
    Protected Overrides Sub OnPaint(pe As System.Windows.Forms.PaintEventArgs)
        MyBase.OnPaint(pe)
        If Not InDesigner() Then Return

        Using pen As New Pen(Color.Gray) With {.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash}
            pe.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1)
        End Using
        TextRenderer.DrawText(pe.Graphics, "Lottie Box", Font, ClientRectangle, Color.Gray,
                              TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.SingleLine)
    End Sub

    Protected Overrides Sub OnSizeChanged(e As EventArgs)
        MyBase.OnSizeChanged(e)
        ' اگر در حال پخش نیست، فریم فعلی را با اندازهٔ جدید دوباره رندر کن
        If _anim IsNot Nothing AndAlso Not _timer.Enabled Then ShowFrame()
    End Sub

    Protected Overrides Sub OnHandleCreated(e As EventArgs)
        MyBase.OnHandleCreated(e)
        If InDesigner() Then Return
        If _anim IsNot Nothing AndAlso Not _timer.Enabled Then ShowFrame()
        If _autoStart AndAlso Not _timer.Enabled Then Play()
    End Sub

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing Then
            _timer.Stop()
            _timer.Dispose()
            If _anim IsNot Nothing Then _anim.Dispose() : _anim = Nothing
            Image = Nothing
            If _current IsNot Nothing Then _current.Dispose() : _current = Nothing
        End If
        MyBase.Dispose(disposing)
    End Sub

#End Region

End Class

''' <summary>دیالوگ انتخاب فایل در Property Window با فیلتر json و lottie</summary>
Public Class LottieFileNameEditor
    Inherits System.Windows.Forms.Design.FileNameEditor

    Protected Overrides Sub InitializeDialog(openFileDialog As OpenFileDialog)
        MyBase.InitializeDialog(openFileDialog)
        openFileDialog.Title = "Select Lottie animation"
        openFileDialog.Filter = "Lottie files (*.json;*.lottie)|*.json;*.lottie|JSON files (*.json)|*.json|dotLottie files (*.lottie)|*.lottie|All files (*.*)|*.*"
        openFileDialog.FilterIndex = 1
    End Sub
End Class

''' <summary>Designer کنترل: منوی Tasks (فلش کوچک بالای کنترل) را با گزینه‌های Lottie جایگزین می‌کند</summary>
Public Class LottieAnimatorControlDesigner
    Inherits System.Windows.Forms.Design.ControlDesigner

    Private _lists As DesignerActionListCollection

    Public Overrides ReadOnly Property ActionLists As DesignerActionListCollection
        Get
            If _lists Is Nothing Then
                _lists = New DesignerActionListCollection()
                _lists.Add(New LottieActionList(Me.Component))
            End If
            Return _lists
        End Get
    End Property
End Class

Public Class LottieActionList
    Inherits DesignerActionList

    Private ReadOnly _ctl As LottieAnimatorControl

    Public Sub New(component As IComponent)
        MyBase.New(component)
        _ctl = DirectCast(component, LottieAnimatorControl)
    End Sub

    Private Sub SetProp(name As String, value As Object)
        TypeDescriptor.GetProperties(_ctl)(name).SetValue(_ctl, value)
    End Sub

    <Editor(GetType(LottieFileNameEditor), GetType(UITypeEditor))>
    Public Property LottieFile As String
        Get
            Return _ctl.LottieFile
        End Get
        Set(value As String)
            SetProp("LottieFile", value)
        End Set
    End Property

    Public Property SizeMode As PictureBoxSizeMode
        Get
            Return _ctl.SizeMode
        End Get
        Set(value As PictureBoxSizeMode)
            SetProp("SizeMode", value)
        End Set
    End Property

    Public Property FPS As Integer
        Get
            Return _ctl.FPS
        End Get
        Set(value As Integer)
            SetProp("FPS", value)
        End Set
    End Property

    Public Property [Loop] As Boolean
        Get
            Return _ctl.Loop
        End Get
        Set(value As Boolean)
            SetProp("Loop", value)
        End Set
    End Property

    Public Property AutoStart As Boolean
        Get
            Return _ctl.AutoStart
        End Get
        Set(value As Boolean)
            SetProp("AutoStart", value)
        End Set
    End Property

    Public Overrides Function GetSortedActionItems() As DesignerActionItemCollection
        Dim items As New DesignerActionItemCollection()
        items.Add(New DesignerActionHeaderItem("Lottie"))
        items.Add(New DesignerActionPropertyItem("LottieFile", "Lottie File", "Lottie", "مسیر فایل .json یا .lottie"))
        items.Add(New DesignerActionPropertyItem("SizeMode", "Size Mode", "Lottie"))
        items.Add(New DesignerActionPropertyItem("FPS", "FPS", "Lottie"))
        items.Add(New DesignerActionPropertyItem("Loop", "Loop", "Lottie"))
        items.Add(New DesignerActionPropertyItem("AutoStart", "Auto Start", "Lottie"))
        Return items
    End Function
End Class
