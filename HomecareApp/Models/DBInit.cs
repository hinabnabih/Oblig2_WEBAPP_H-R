namespace HomecareApp.Models
{
    public static class DBInit
    {
        public static void Seed(IApplicationBuilder app)
        {
            using var serviceScope = app.ApplicationServices.CreateScope();
            var context = serviceScope.ServiceProvider.GetRequiredService<HomecareDbContext>();
            
            context.Database.EnsureDeleted();
            context.Database.EnsureCreated();

            if (!context.AvailableDays.Any())
            {
                var availableDays = new List<AvailableDay>
                {
                    new AvailableDay { 
                        Date = DateTime.Today.AddDays(1), 
                        HealthcareWorker = "Dr. Smith",
                        Notes = "Morning shift"
                    },
                    new AvailableDay { 
                        Date = DateTime.Today.AddDays(2), 
                        HealthcareWorker = "Nurse Johnson",
                        Notes = "Full day available"
                    }
                };
                context.AddRange(availableDays);
                context.SaveChanges();
            }

            if (!context.Appointments.Any())
            {
                var appointments = new List<Appointment>
                {
                    new Appointment {
                        AvailableDayId = 1,
                        PatientName = "John Doe",
                        TaskType = "Medication Reminder",
                        Description = "Morning medication",
                        StartTime = new TimeSpan(9, 0, 0),
                        EndTime = new TimeSpan(9, 30, 0)
                    }
                };
                context.AddRange(appointments);
                context.SaveChanges();
            }
        }
    }
}