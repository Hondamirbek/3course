function main()
    % Очистка окружения
    clear; clc; close all;
    
    % Границы изменения параметров для Варианта 10
    a1_min = -3; a1_max = 3;
    a2_min = -2; a2_max = 4;
    colorF1 = [0 0.5 0];      % Тёмно-зелёный
    colorF2 = [1 0.5 0];      % Оранжевый
    colorAnalytic = [0.5 0 0.5]; % Фиолетовый
    colorGridP = [0.8 0 0.3]; % Малиновый
    colorSobolP = [0 0.6 0.6]; % Бирюзовый
    
    %% ====================================================================
    %% 1. График теоретических множеств уровней и аналитической кривой
    %% ====================================================================
    [a1_grid, a2_grid] = meshgrid(linspace(a1_min, a1_max, 400), ...
                                  linspace(a2_min, a2_max, 400));
    z1 = phi1_func(a1_grid, a2_grid);
    z2 = phi2_func(a1_grid, a2_grid);
    
    figure('Color', 'w', 'Position', [100, 100, 1100, 500], 'Name', 'Теоретический анализ (Вариант 10)');
    
    % Левый график: Пространство параметров
    subplot(1, 2, 1);
    hold on;
    contour(a1_grid, a2_grid, z1, 20, 'Color', colorF1); 
    contour(a1_grid, a2_grid, z2, 20, 'Color', colorF2); 
    
    [a1_an, a2_an] = analytic_pareto_curve(100);
    plot(a1_an, a2_an, 'Color', colorAnalytic, 'LineWidth', 4); % Истинная кривая Парето
    
    % Точки минимумов
    plot(0, 3, 'o', 'MarkerFaceColor', colorF1, 'MarkerEdgeColor', 'k', 'MarkerSize', 10); 
    plot(0, 0, 'o', 'MarkerFaceColor', colorF2, 'MarkerEdgeColor', 'k', 'MarkerSize', 10); 
    
    xlim([a1_min, a1_max]); ylim([a2_min, a2_max]);
    xlabel('\alpha_1'); ylabel('\alpha_2');
    title('Пространство параметров');
    grid on;
    
    
    
    % Правый график: Пространство критериев (Аналитически)
    subplot(1, 2, 2);
    f1_an = phi1_func(a1_an, a2_an);
    f2_an = phi2_func(a1_an, a2_an);
    plot(f1_an, f2_an, 'Color', colorAnalytic, 'LineWidth', 4);
    xlabel('\Phi_1'); ylabel('\Phi_2');
    title('Пространство критериев');
    grid on;
    
    %% ====================================================================
    %% 2. Аппроксимация решеткой и ЛП-tau (Соболь)
    %% ====================================================================
    N_values = [2000, 4000, 6000]; 
    
    for n = N_values
        % --- А. КУБИЧЕСКАЯ РЕШЕТКА ---
        grid_side = floor(sqrt(n)); 
        a1_lin = linspace(a1_min, a1_max, grid_side);
        a2_lin = linspace(a2_min, a2_max, grid_side);
        [A1, A2] = meshgrid(a1_lin, a2_lin);
        grid_points = [A1(:), A2(:)];
        
        scores_grid = [phi1_func(grid_points(:,1), grid_points(:,2)), ...
                       phi2_func(grid_points(:,1), grid_points(:,2))];
        pareto_idx_grid = get_pareto_front(scores_grid);
        
        % --- Б. ЛП-tau ПОСЛЕДОВАТЕЛЬНОСТЬ (СОБОЛЬ) ---
        p = sobolset(2, 'Skip', 1); 
        sobol_raw = net(p, n);
        sobol_points = [a1_min + (a1_max - a1_min)*sobol_raw(:,1), ...
                        a2_min + (a2_max - a2_min)*sobol_raw(:,2)];
                    
        scores_sobol = [phi1_func(sobol_points(:,1), sobol_points(:,2)), ...
                        phi2_func(sobol_points(:,1), sobol_points(:,2))];
        pareto_idx_sobol = get_pareto_front(scores_sobol);
        
        % --- В. ПОСТРОЕНИЕ ГРАФИКОВ ---
        figure('Name', ['N = ' num2str(n)], 'Color', 'w', 'Position', [150, 150, 1100, 850]);
        
        % 1. Решетка: Параметры
        subplot(2,2,1); hold on;
        plot(grid_points(:,1), grid_points(:,2), '.', 'Color', [0.9 0.9 0.9]);
        plot(grid_points(pareto_idx_grid,1), grid_points(pareto_idx_grid,2), '.', 'Color', colorGridP, 'MarkerSize', 12);
        plot(a1_an, a2_an, 'Color', colorAnalytic, 'LineWidth', 2);
        xlabel('\alpha_1'); ylabel('\alpha_2');
        title(['Решетка: Параметры (N=' num2str(size(grid_points,1)) ')']); grid on;
        
        % 2. Решетка: Критерии
        subplot(2,2,2); hold on;
        plot(scores_grid(:,1), scores_grid(:,2), '.', 'Color', [0.9 0.9 0.9]);
        plot(scores_grid(pareto_idx_grid,1), scores_grid(pareto_idx_grid,2), '.', 'Color', colorGridP, 'MarkerSize', 12);
        plot(f1_an, f2_an, 'Color', colorAnalytic, 'LineWidth', 2);
        xlabel('\Phi_1'); ylabel('\Phi_2');
        title('Решетка: Критерии'); grid on;
        
        % 3. Соболь: Параметры
        subplot(2,2,3); hold on;
        plot(sobol_points(:,1), sobol_points(:,2), '.', 'Color', [0.9 0.9 0.9]);
        plot(sobol_points(pareto_idx_sobol,1), sobol_points(pareto_idx_sobol,2), '.', 'Color', colorSobolP, 'MarkerSize', 12);
        plot(a1_an, a2_an, 'Color', colorAnalytic, 'LineWidth', 2);
        xlabel('\alpha_1'); ylabel('\alpha_2');
        title(['ЛП-\tau (Соболь): Параметры (N=' num2str(n) ')']); grid on;
        
        % 4. Соболь: Критерии
        subplot(2,2,4); hold on;
        plot(scores_sobol(:,1), scores_sobol(:,2), '.', 'Color', [0.9 0.9 0.9]);
        plot(scores_sobol(pareto_idx_sobol,1), scores_sobol(pareto_idx_sobol,2), '.', 'Color', colorSobolP, 'MarkerSize', 12);
        plot(f1_an, f2_an, 'Color', colorAnalytic, 'LineWidth', 2);
        xlabel('\Phi_1'); ylabel('\Phi_2');
        title('ЛП-\tau (Соболь): Критерии'); grid on;
    end
end

function f = phi1_func(a1, a2)
    f = a1.^2 + 4 .* (a2 - 3).^2; 
end

function f = phi2_func(a1, a2)
    f = 4 .* a1.^2 + a2.^2; 
end

function [a1, a2] = analytic_pareto_curve(num_points)
    a1 = zeros(1, num_points);
    a2 = linspace(0, 3, num_points); 
end

function idx = get_pareto_front(scores)
    [sorted_scores, s_idx] = sortrows(scores, 1);
    n_pts = size(scores, 1);
    keep = false(n_pts, 1);
    min_f2 = inf;
    for i = 1:n_pts
        if sorted_scores(i, 2) < min_f2
            keep(i) = true;
            min_f2 = sorted_scores(i, 2);
        end
    end
    idx = s_idx(keep);
end