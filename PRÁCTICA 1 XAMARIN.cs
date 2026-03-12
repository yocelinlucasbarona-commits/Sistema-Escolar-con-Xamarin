public class Alumno
{
 public int Id { get; set; }
 public string Nombre { get; set; }
}
public class Materia
{
 public int Id { get; set; }
 public string Nombre { get; set; }
}
public class Calificacion
{
 public string Alumno { get; set; }
 public string Materia { get; set; }
 public double Nota { get; set; }
}
<ContentPage xmlns="http://xamarin.com/schemas/2014/forms"
 xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
 x:Class="SistemaEscolar.MainPage">
 <StackLayout Padding="30">
 <Label
 Text="Sistema Escolar"
 FontSize="28"
 HorizontalOptions="Center"/>
 <Button
 Text="Gestión de Alumnos"
 Clicked="IrAlumnos"/>
En esta parte se declara al alumno
En esta parte se declara la materia
En esta parte se declara al alumno
En esta parte se declara la calificación
Aquí empieza el código para la
página principal
 <Button
 Text="Registrar Calificaciones"
 Clicked="IrCalificaciones"/>
 <Button
 Text="Ver Promedios"
 Clicked="IrPromedios"/>
 </StackLayout>
</ContentPage>
<ContentPage xmlns="http://xamarin.com/schemas/2014/forms"
 x:Class="SistemaEscolar.AlumnosPage">
 <StackLayout Padding="20">
 <Label Text="Registro de Alumnos"
 FontSize="24"/>
 <Entry
 x:Name="nombreAlumno"
 Placeholder="Nombre del alumno"/>
 <Button
 Text="Agregar Alumno"
 Clicked="AgregarAlumno"/>
 <ListView x:Name="listaAlumnos">
 <ListView.ItemTemplate>
 <DataTemplate>
 <TextCell Text="{Binding Nombre}"/>
 </DataTemplate>
 </ListView.ItemTemplate>
 </ListView>
Aquí empieza el código para la
página de alumnos
 </StackLayout>
</ContentPage>
<ContentPage xmlns="http://xamarin.com/schemas/2014/forms"
 x:Class="SistemaEscolar.CalificacionesPage">
 <StackLayout Padding="20">
 <Label
 Text="Registro de Calificaciones"
 FontSize="24"/>
 <Entry
 x:Name="alumno"
 Placeholder="Alumno"/>
 <Entry
 x:Name="materia"
 Placeholder="Materia"/>
 <Entry
 x:Name="nota"
 Placeholder="Calificación"
 Keyboard="Numeric"/>
 <Button
 Text="Guardar"
 Clicked="GuardarCalificacion"/>
 </StackLayout>
</ContentPage>
using System.Collections.Generic;
using System.Linq;
public class SistemaViewModel
{
Aquí empieza el código para registrar
las calificaciones
Aquí empieza el código para el
modelo escolar
 public List<Alumno> alumnos = new List<Alumno>();
 public List<Calificacion> calificaciones = new List<Calificacion>();
 public void AgregarAlumno(string nombre)
 {
 alumnos.Add(new Alumno { Nombre = nombre });
 }
 public void AgregarCalificacion(string alumno, string materia, double nota)
 {
 calificaciones.Add(new Calificacion
 {
 Alumno = alumno,
 Materia = materia,
 Nota = nota
 });
 }
 public double CalcularPromedio(string alumno)
 {
 var notas = calificaciones
 .Where(c => c.Alumno == alumno)
 .Select(c => c.Nota);
 return notas.Average();
 }
}