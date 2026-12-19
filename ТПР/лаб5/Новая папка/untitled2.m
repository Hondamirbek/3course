clear; clc; close all;

% --- Границы области D ---
a1_min = -4; a1_max = 4;
a2_min = -6; a2_max = 6;

% --- Аналитическая кривая Парето (для сравнения) ---
[a1_an, a2_an] = analytic_pareto_curve(200);
f1_an = phi1_func(a1_an, a2_an);
f2_an = phi2_func(a1_an, a2_an);

%% === ЗАДАНИЕ d: Кубическая решётка ===
N_values = [2000, 5000, 10000];

for n = N_values
    grid_side = floor(sqrt(n));  % сторона квадратной решётки
    a1_lin = linspace(a1_min, a1_max, grid_side);
    a2_lin = linspace(a2_min, a2_max, grid_side);
    [A1, A2] = meshgrid(a1_lin, a2_lin);
    grid_pts = [A1(:), A2(:)];

    % Вычисляем критерии для всех точек решётки
    F1_grid = phi1_func(grid_pts(:,1), grid_pts(:,2));
    F2_grid = phi2_func(grid_pts(:,1), grid_pts(:,2));
    scores_grid = [F1_grid, F2_grid];

    % Программный поиск фронта Парето
    pareto_mask_grid = get_pareto_front(scores_grid);

    % --- График d: пространство параметров ---
    figure('Name', ['Решётка N=' num2str(n)], 'Color', 'w', 'Position', [100 100 1100 480]);
    
    subplot(1, 2, 1); hold on;
    plot(grid_pts(:,1), grid_pts(:,2), '.', 'Color', [0.8 0.8 0.8], 'MarkerSize', 3);
    plot(grid_pts(pareto_mask_grid,1), grid_pts(pareto_mask_grid,2), ...
         'r.', 'MarkerSize', 10);
    plot(a1_an, a2_an, 'k-', 'LineWidth', 2);
    legend('Все точки решётки', 'Точки Парето', 'Аналит. кривая', 'Location','best');
    xlabel('\alpha_1'); ylabel('\alpha_2');
    title(['Решётка: Пространство параметров (N=' num2str(n) ', ' num2str(grid_side) 'x' num2str(grid_side) ')']);
    xlim([a1_min a1_max]); ylim([a2_min a2_max]); grid on;

    % --- График d: пространство критериев ---
    subplot(1, 2, 2); hold on;
    plot(scores_grid(:,1), scores_grid(:,2), '.', 'Color', [0.8 0.8 0.8], 'MarkerSize', 3);
    plot(scores_grid(pareto_mask_grid,1), scores_grid(pareto_mask_grid,2), ...
         'r.', 'MarkerSize', 10);
    plot(f1_an, f2_an, 'k-', 'LineWidth', 2);
    legend('Все точки', 'Точки Парето', 'Аналит. кривая', 'Location','best');
    xlabel('\Phi_1'); ylabel('\Phi_2');
    title(['Решётка: Пространство критериев (N=' num2str(n) ')']);
    grid on;
end

%% === ЗАДАНИЕ e: ЛПτ последовательность (Соболь) ===
for n = N_values
    % Генерация последовательности Соболя
    try
        p = sobolset(2, 'Skip', 1);
        sobol_raw = net(p, n);
    catch
        warning('sobolset не найден. Используются псевдослучайные числа.');
        sobol_raw = rand(n, 2);
    end

    % Масштабирование в область D
    sobol_pts = zeros(n, 2);
    sobol_pts(:,1) = a1_min + (a1_max - a1_min) * sobol_raw(:,1);
    sobol_pts(:,2) = a2_min + (a2_max - a2_min) * sobol_raw(:,2);

    % Вычисляем критерии
    F1_sobol = phi1_func(sobol_pts(:,1), sobol_pts(:,2));
    F2_sobol = phi2_func(sobol_pts(:,1), sobol_pts(:,2));
    scores_sobol = [F1_sobol, F2_sobol];

    % Программный поиск фронта Парето
    pareto_mask_sobol = get_pareto_front(scores_sobol);

    % --- График e: пространство параметров ---
    figure('Name', ['ЛПτ N=' num2str(n)], 'Color', 'w', 'Position', [150 150 1100 480]);
    
    subplot(1, 2, 1); hold on;
    plot(sobol_pts(:,1), sobol_pts(:,2), '.', 'Color', [0.8 0.8 0.8], 'MarkerSize', 3);
    plot(sobol_pts(pareto_mask_sobol,1), sobol_pts(pareto_mask_sobol,2), ...
         'b.', 'MarkerSize', 10);
    plot(a1_an, a2_an, 'k-', 'LineWidth', 2);
    legend('Все точки ЛПτ', 'Точки Парето', 'Аналит. кривая', 'Location','best');
    xlabel('\alpha_1'); ylabel('\alpha_2');
    title(['ЛПτ: Пространство параметров (N=' num2str(n) ')']);
    xlim([a1_min a1_max]); ylim([a2_min a2_max]); grid on;

    % --- График e: пространство критериев ---
    subplot(1, 2, 2); hold on;
    plot(scores_sobol(:,1), scores_sobol(:,2), '.', 'Color', [0.8 0.8 0.8], 'MarkerSize', 3);
    plot(scores_sobol(pareto_mask_sobol,1), scores_sobol(pareto_mask_sobol,2), ...
         'b.', 'MarkerSize', 10);
    plot(f1_an, f2_an, 'k-', 'LineWidth', 2);
    legend('Все точки', 'Точки Парето', 'Аналит. кривая', 'Location','best');
    xlabel('\Phi_1'); ylabel('\Phi_2');
    title(['ЛПτ: Пространство критериев (N=' num2str(n) ')']);
    grid on;
end

%% === Вспомогательные функции ===

function f = phi1_func(a1, a2)
    f = 4 * a1.^2 + (a2.^2 - 4);
end

function f = phi2_func(a1, a2)
    f = (a1 + 2).^2 + (a2 - 1).^2;
end

function [a1, a2] = analytic_pareto_curve(num_points)
    % Кривая Парето: a2 = 4*a1 / (3*a1 - 2), a1 in [-2, 0]
    % Избегаем особую точку a1 = 2/3 (не входит в [-2,0])
    a1 = linspace(-2, 0, num_points);
    a2 = (4 * a1) ./ (3 * a1 - 2);
end

function mask = get_pareto_front(scores)
    % Возвращает логический вектор: true = точка на фронте Парето
    % Минимизация обоих критериев
    [sorted, s_idx] = sortrows(scores, 1);  % сортировка по Ф1
    n = size(scores, 1);
    keep = false(n, 1);
    min_f2 = inf;

    for i = 1:n
        if sorted(i, 2) < min_f2      % строго лучше по Ф2
            keep(i) = true;
            min_f2 = sorted(i, 2);
        end
    end

    % Переводим индексы обратно в исходный порядок
    full_mask = false(n, 1);
    full_mask(s_idx(keep)) = true;
    mask = full_mask;
end