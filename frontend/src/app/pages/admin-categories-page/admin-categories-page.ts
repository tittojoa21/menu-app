import { Component, inject, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Category, NewCategory } from '../../interfaces/category';
import { CategoriesService } from '../../services/categories-service';
import { confirmAction, Toast } from '../../utils/modals';

@Component({
  selector: 'app-admin-categories-page',
  imports: [FormsModule],
  templateUrl: './admin-categories-page.html'
})
export class AdminCategoriesPage implements OnInit {
  categoriesService = inject(CategoriesService);
  categories: Category[] = [];
  editingId: number | null = null;
  category: NewCategory = { name: '', description: '', imageUrl: '' };

  async ngOnInit() {
    await this.loadCategories();
  }

  async loadCategories() {
    this.categories = await this.categoriesService.getMine();
  }

  edit(category: Category) {
    this.editingId = category.id;
    this.category = {
      name: category.name,
      description: category.description,
      imageUrl: category.imageUrl
    };
  }

  cancel() {
    this.editingId = null;
    this.category = { name: '', description: '', imageUrl: '' };
  }

  async save() {
    if (this.editingId) {
      await this.categoriesService.update(this.editingId, this.category);
    } else {
      await this.categoriesService.create(this.category);
    }
    Toast.fire({ icon: 'success', title: 'Categoría guardada' });
    this.cancel();
    await this.loadCategories();
  }

  async deleteCategory(category: Category) {
    const confirmed = await confirmAction(
      'Borrar categoría',
      '¿Borrar ' + category.name + '? También se borran sus productos.',
      'Borrar'
    );
    if (!confirmed) return;

    await this.categoriesService.delete(category.id);
    Toast.fire({ icon: 'success', title: 'Categoría borrada' });
    await this.loadCategories();
  }
}
