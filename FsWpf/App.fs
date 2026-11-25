module FsWpf.App
open System
open System.Windows
open System.Windows.Controls

open System.Windows
open System.Windows.Controls
open System.Windows.Markup
open System.Windows.Media
open System.Xml

open System.IO

let getCodeBehindWindow() =
    let w = new Window()
    let b = new Button(Content = "Hello from WPF!")
    b.Click.Add(fun _ -> w.Close())
    w.Content <- b
    w

let a = 
    let reader = XmlReader.Create(Path.Combine(__SOURCE_DIRECTORY__,"App.xaml"))
    XamlReader.Load(reader) :?> Application

let w = 
    let reader = XmlReader.Create(Path.Combine(__SOURCE_DIRECTORY__,"FirstMetroWindow.xaml"))
    let this = XamlReader.Load(reader) :?> Window
    let btn = this.FindName("btn") :?> Button
    btn.Click.Add(fun _ ->
        // Save the Button to a string.
        let sv = XamlWriter.Save(this)
        File.WriteAllText("d:\w.xaml",sv)
        MessageBox.Show("ok!") |> ignore
    )
    this

[<STAThread>]
do a.Run(w) |> ignore
