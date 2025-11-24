using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.Windows;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore.Query.Internal;



namespace lab4_5.ViewModels
{
    public class Reply : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        protected bool SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value)) return false;
            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }
        private int id;
        [Key]
        public int Id
        {
            get => id;
            set => SetField(ref id, value);
        }

        private string username;
        public string Username
        {
            get => username;
            set => SetField(ref username, value);
        }

        private string item;
        public string Item
        {
            get => item;
            set => SetField(ref item, value);
        }

        private int? parentReviewId;
        public int? ParentReviewId
        {
            get => parentReviewId;
            set => SetField(ref parentReviewId, value);
        }

        private string review;
        public string Review
        {
            get => review;
            set => SetField(ref review, value);
        }

        private DateTime createAt;
        public DateTime CreateAt
        {
            get => createAt;
            set => SetField(ref createAt, value);
        }
        private int SetId()
        {
            int[] ids;
            int forset = 1;
            using (var context = new AppDbContext())
            {
                ids = context.Reviews.Select(k=>k.Id).ToArray();
            }
            foreach (var id in ids)
                if (forset == id) forset++;
                else return forset;
            return forset;
        }
        public ICommand AddReviewCommand { get; }
        public ICommand DeleteReviewCommand { get; }
        public Reply() {
            AddReviewCommand = new RelayCommand(AddReview);
            DeleteReviewCommand = new RelayCommand(DeleteReview);
        }
        public Reply(Item item)
        {
            Id = SetId();
            Username = UserViewModel.Instance.User.Name;
            Item = item.Name;
            ParentReviewId = null;
            Review = string.Empty;
            CreateAt = DateTime.Now;
            AddReviewCommand = new RelayCommand(AddReview);
            DeleteReviewCommand = new RelayCommand(DeleteReview);
        }
        public Reply(int ParentId)
        {
            Id = SetId();
            Username = UserViewModel.Instance.User.Name;
            ParentReviewId = ParentId;
            using (var context = new AppDbContext())
            {
                var find = context.Reviews.Find(ParentReviewId);
                this.Item = find.Item;
            }
            Review = string.Empty;
            CreateAt = DateTime.Now;
            AddReviewCommand = new RelayCommand(AddReview);
            DeleteReviewCommand = new RelayCommand(DeleteReview);
        }
        void AddReview()
        {
            using (var context = new AppDbContext())
            {
                context.Reviews.Add(this);
                context.SaveChanges();
                if (ParentReviewId != null)
                {
                    foreach (var review in Reviews._Reviews)
                        if (review.Id == this.ParentReviewId)
                            review.OnPropertyChanged("Id");
                }
                else
                {
                    this.OnPropertyChanged("Item");
                    Reviews.LoadReviews();
                }
            }
        }
        void DeleteReview()
        {
            using (var context = new AppDbContext())
            {
                context.Reviews.Remove(this);
                Reply? reply = null;
                foreach(var item in context.Reviews)
                    if (item.ParentReviewId == this.Id) reply = item;
                if (reply != null)
                    context.Remove(reply);
                context.SaveChanges();
                Reviews.LoadReviews();
            }
        }

    }


    class Reviews : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        protected bool SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value)) return false;
            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }
        public static Item Item { get; set; }

        public Reviews(Item item)
        {
            Item = item;
            LoadReviews();
        }
        public static ObservableCollection<Reply> _Reviews { get; } = new ObservableCollection<Reply>();

        public static void LoadReviews()
        {
            _Reviews.Clear();
            using (var context = new AppDbContext())
            {
                foreach (var review in context.Reviews)
                {
                    if (review.Item == Item.Name && review.ParentReviewId == null)
                        _Reviews.Add(review);
                }
            }
        } 
    }
}
