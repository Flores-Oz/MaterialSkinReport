using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reports
{
    public partial class Reporte
    {
        //Carga de Vistas
        /* 1) vw_AlumnosPorCurso_Asistencias */
        private void Cargar_AlumnosPorCurso_Asistencias()
        {
            var q = from v in connec.vw_AlumnosPorCurso_Asistencias
                    select v;
            LlenarListView(q);
        }

        /* 2) vw_AlumnosPorSemestreJornada */
        private void Cargar_AlumnosPorSemestreJornada()
        {
            var q = from v in connec.vw_AlumnosPorSemestreJornada
                    select v;
            LlenarListView(q);
        }

        /* 3) vw_AsistenciasPorDia */
        private void Cargar_AsistenciasPorDia()
        {
            var q = from v in connec.vw_AsistenciasPorDia
                    orderby v.dia
                    select v;
            LlenarListView(q);
        }

        /* 4) vw_AlumnosPresentesPorDia */
        private void Cargar_AlumnosPresentesPorDia()
        {
            var q = from v in connec.vw_AlumnosPresentesPorDia
                    orderby v.dia, v.alumno
                    select v;
            LlenarListView(q);
        }

        /* 5) vw_CursosAsignadosPorAlumno */
        private void Cargar_CursosAsignadosPorAlumno()
        {
            var q = from v in connec.vw_CursosAsignadosPorAlumno
                    orderby v.alumno, v.codigo_Curso
                    select v;
            LlenarListView(q);
        }

        /* 6) vw_AlumnosSinAsistencias */
        private void Cargar_AlumnosSinAsistencias()
        {
            var q = from v in connec.vw_AlumnosSinAsistencias
                    orderby v.nombre_carrera, v.alumno
                    select v;
            LlenarListView(q);
        }

        /* 7) vw_AlumnosPorCarrera */
        private void Cargar_AlumnosPorCarrera()
        {
            var q = from v in connec.vw_AlumnosPorCarrera
                    orderby v.nombre_carrera
                    select v;
            LlenarListView(q);
        }

        /* 8) vw_AsistenciaProfesoresPorDia */
        private void Cargar_AsistenciaProfesoresPorDia()
        {
            var q = from v in connec.vw_AsistenciaProfesoresPorDia
                    orderby v.dia, v.profesor
                    select v;
            LlenarListView(q);
        }

        /* 9A) vw_AsistenciasPorCongreso */
        private void Cargar_AsistenciasPorCongreso()
        {
            var q = from v in connec.vw_AsistenciasPorCongreso
                    orderby v.codigo_congreso
                    select v;
            LlenarListView(q);
        }

        /* 9B) vw_AsistenciasPorTipoCongresoAnio */
        private void Cargar_AsistenciasPorTipoCongresoAnio()
        {
            var q = from v in connec.vw_AsistenciasPorTipoCongresoAnio
                    orderby v.anio, v.nombre_congreso
                    select v;
            LlenarListView(q);
        }
    }
}
