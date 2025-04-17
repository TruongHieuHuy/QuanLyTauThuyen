using System;
using System.ComponentModel;
using System.Windows;

namespace QuanLyTauThuyen.ViewModels
{
    public class ForgotpassViewModel : INotifyPropertyChanged
    {
        private string _username;
        private string _email;

        public string Username
        {
            get => _username;
            set
            {
                _username = value;
                OnPropertyChanged(nameof(Username));
            }
        }

        public string Email
        {
            get => _email;
            set
            {
                _email = value;
                OnPropertyChanged(nameof(Email));
            }
        }

        public void Submit()
        {
            // Logic to handle password recovery
            MessageBox.Show("Password recovery instructions sent to " + Email);
        }

        public void Cancel()
        {
            // Logic to handle cancel action
            MessageBox.Show("Password recovery canceled.");
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}